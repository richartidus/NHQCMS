using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Mvc;
using System.Xml.Linq;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Common;
using Nato.Cms.Common.WordAutomation.Archiving;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.WordDocumentGeneration;
using Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Generates a <see cref="Meeting"/> zip file.
    /// </summary>
    public class MeetingFileController : CmsController
    {
        /// <summary>
        /// Document revision service.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Contains each line of the error log file contained within the root of the .zip file.
        /// </summary>
        private readonly List<string> _errorLogLines = new List<string>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingFileController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for working with DB data.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        public MeetingFileController(ILogger logger, UnitOfWork unitOfWork, IDocumentRevisionService documentRevisionService)
            : base(logger, unitOfWork)
        {
            _documentRevisionService = documentRevisionService;
        }

        /// <summary>
        /// Generates the <see cref="Meeting"/> zip file.
        /// </summary>
        /// <param name="id">The <see cref="Meeting"/> identifier to use.</param>
        /// <returns>The <see cref="FileStreamResult"/> of the <see cref="Meeting"/> zip file.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewAgenda, "id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult GenerateMeetingZipFolder(int id)
        {
            try
            {
                var meeting = GetRepository<Meeting>().Get(id);

                // Generate the zip file.
                var memoryStream = new MemoryStream();
                using (var zipFile = new DotNetZipWrapper())
                {
                    // Populate the folders.
                    PopulateAgendaFolder(meeting, zipFile);
                    PopulateReferencesFolder(meeting, zipFile);
                    PopulateSubmissionsFolder(meeting, zipFile);

                    // Write out the error log file.
                    WriteOutErrors(zipFile);

                    // Save the zip file to the memory stream.
                    zipFile.Save(memoryStream);

                    // Reset pointer, as needs to be at begining before passing it to be written to the zip file.
                    memoryStream.Seek(0, SeekOrigin.Begin);
                }

                // Return the Meeting zip file.
                return new FileStreamResult(memoryStream, "application/zip")
                {
                    FileDownloadName = $"{NumberOrdinal.Ordinal(meeting.Number)} {meeting.Group.Name} Meeting.zip"
                };
            }
            catch (EntityNotFoundException)
            {
                var errorView = new ErrorAlertView
                {
                    Title = "Meeting Not Found.",
                    Message = "No Meeting could be found."
                };
                return errorView.ErrorViewResult;
            }
        }

        /// <summary>
        /// Populate the Agenda folder.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to use.</param>
        /// <param name="zipFile">The zip file to populate.</param>
        private void PopulateAgendaFolder(Meeting meeting, DotNetZipWrapper zipFile)
        {
            // Create Agenda directories.
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.AgendaDirectory);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.AgendaDirectoryAgenda);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.AgendaDirectoryRecordOfMeeting);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.AgendaDirectoryActionItemStatusList);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.AgendaDirectoryMovementRecord);

            // Do we have a Meeting Agenda?
            if (meeting.Agenda != null)
            {
                // Generate and add the Meeting Agenda document.
                var agendaDocument = MeetingDocumentFactory.CreateAgendaWordDocument(meeting, true);
                zipFile.AddFile(
                    agendaDocument.GetStream(),
                    $@"{MeetingZipDirectoryStructure.AgendaDirectoryAgenda}\{agendaDocument.DocumentName}.docx");

                // Do we also have a Record of Meeting?
                if (meeting.RecordOfMeeting != null)
                {
                    // Generate and add the Record of Meeting document.
                    var recordOfMeetingDocument = MeetingDocumentFactory.CreateRecordOfMeetingWordDocument(meeting, true);
                    zipFile.AddFile(
                        recordOfMeetingDocument.GetStream(),
                        $@"{MeetingZipDirectoryStructure.AgendaDirectoryRecordOfMeeting}\{recordOfMeetingDocument.DocumentName}.docx");
                }
            }

            // Generate and add the Action Item Status List document.
            var actionItemStatusListDocument = GenerateActionItemStatusListDocument(meeting, true);
            if (actionItemStatusListDocument != null)
            {
                zipFile.AddFile(
                    actionItemStatusListDocument.GetStream(),
                    $@"{MeetingZipDirectoryStructure.AgendaDirectoryActionItemStatusList}\{actionItemStatusListDocument.DocumentName}.docx");
            }

            // Generate and add the Movment Record document.
            var movementRecordController = new MovementRecordController(Logger, UnitOfWork);
            var movementRecordDocument = movementRecordController.GenerateMovementRecordWordDocument(meeting.Id, true);
            zipFile.AddFile(
                movementRecordDocument.GetStream(),
                $@"{MeetingZipDirectoryStructure.AgendaDirectoryMovementRecord}\{movementRecordDocument.DocumentName}.docx");
        }

        /// <summary>
        /// Populate the References folder.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to use.</param>
        /// <param name="zipFile">The zip file to populate.</param>
        private void PopulateReferencesFolder(Meeting meeting, DotNetZipWrapper zipFile)
        {
            var currentUser = GetCurrentUser();

            // Create Reference directories.
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.ReferenceDirectory);

            // Do we have a Meeting Agenda?
            if (meeting.Agenda != null)
            {
                // For each section header...
                foreach (var agendaSectionHeader in meeting.Agenda.AgendaSectionHeaders.OrderBy(s => s.Position))
                {
                    // For each agenda item...
                    foreach (var agendaItem in agendaSectionHeader.AgendaAgendaItems.OrderBy(a => a.Position))
                    {
                        // Do we have any references for the agenda item?
                        if (agendaItem.AgendaReferences.Any())
                        {
                            // Create the reference folder for the agenda item.
                            var referenceFolder = $@"{MeetingZipDirectoryStructure.ReferenceDirectory}\{agendaSectionHeader.Position}_{agendaItem.Position} {agendaItem.Name}";
                            zipFile.CreateDirectory(referenceFolder);

                            // Add each agenda item reference to the zip file.
                            foreach (var reference in agendaItem.AgendaReferences.OrderBy(r => r.Position))
                            {
                                if (reference.Revision.PublishedFile != null)
                                {
                                    try
                                    {
                                        var referenceRevisionFileStream = _documentRevisionService.PublishedFileStream(
                                            reference.Revision,
                                            reference.Revision.PublishedFile,
                                            currentUser);
                                        zipFile.AddFile(
                                            referenceRevisionFileStream,
                                            $@"{referenceFolder}\{reference.Revision.PublishedFile.FullFileName}");
                                    }
                                    catch (RevisionFileNotFoundException exception)
                                    {
                                        ErrorFileNotFound(referenceFolder, exception.Message);
                                    }
                                }
                                else
                                {
                                    ErrorFileNotFound(referenceFolder, $"Published file {reference.Revision.DocumentNumberForRevision} does not exist");
                                }
                            }
                        }
                    }
                }

                // For each action item....
                foreach (var actionItem in GetActionItemsForMeeting(meeting))
                {
                    // Add each response to the zip file.
                    foreach (var response in actionItem.ActionItemResponses)
                    {
                        // Determine the reference folder for the response.
                        var referenceResponseLocation = MeetingZipDirectoryStructure.ReferenceDirectory;
                        var recordActionItem = response.ActionItem as RecordActionItem;
                        if (recordActionItem != null)
                        {
                            referenceResponseLocation = $@"{referenceResponseLocation}/{recordActionItem.RecordAgendaItem.RecordSectionHeader.Position}_{recordActionItem.RecordAgendaItem.Position} {recordActionItem.RecordAgendaItem.Name}";
                        }
                        else
                        {
                            var agendaActionItem = response.ActionItem as AgendaActionItem;
                            referenceResponseLocation = $@"{referenceResponseLocation}/{agendaActionItem.AgendaAgendaItem.AgendaSectionHeader.Position}_{agendaActionItem.AgendaAgendaItem.Position} {agendaActionItem.AgendaAgendaItem.Name}";
                        }

                        // Add the response to the reference folder.
                        if (response.Revision.PublishedFile != null)
                        {
                            try
                            {
                                var responseRevisionFileStream = _documentRevisionService.PublishedFileStream(
                                    response.Revision,
                                    response.Revision.PublishedFile,
                                    currentUser);
                                zipFile.AddFile(
                                    responseRevisionFileStream,
                                    $@"{referenceResponseLocation}\{response.Revision.PublishedFile.FullFileName}");
                            }
                            catch (RevisionFileNotFoundException exception)
                            {
                                ErrorFileNotFound(referenceResponseLocation, exception.Message);
                            }
                        }
                        else
                        {
                            ErrorFileNotFound(referenceResponseLocation, $"Published file {response.Revision.DocumentNumberForRevision} does not exist");
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Populate the Submissions folder.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to use.</param>
        /// <param name="zipFile">The zip file to populate.</param>
        private void PopulateSubmissionsFolder(Meeting meeting, DotNetZipWrapper zipFile)
        {
            var currentUser = GetCurrentUser();

            // Create Submission directories.
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectorySingleLinkChangeProposals);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryMultiLinkChangeProposals);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryChangeProposalCommentSheets);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryWorkingPapers);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryInformationPapers);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryPresentations);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryDocuments);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryNoRevisions);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryNoRevisionsSingleLink);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryNoRevisionsMultiLink);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryPreviousMeetingCommentSheets);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryOther);

            // Add each published revisions from this meeting.
            var documentsForGroup = GetRepository<CapabilityTeamDocument>().Get().Where(document => document.SubmittedTo().Id == meeting.Group.Id);
            foreach (var publishedRevision in documentsForGroup.SelectMany(document => document.GetPublishedRevisions(meeting)))
            {
                // Determine where to locate the revision within the submissions folder.
                var revisionSubmissionFolder = FileLocationHelper.DetermineSubmissionFolder(publishedRevision);

                // Add the revision file to the submissions folder.
                if (publishedRevision.PublishedFile != null)
                {
                    try
                    {
                        var responseRevisionFileStream = _documentRevisionService.PublishedFileStream(
                            publishedRevision,
                            publishedRevision.PublishedFile,
                            currentUser);
                        zipFile.AddFile(
                            responseRevisionFileStream,
                            $@"{revisionSubmissionFolder}\{publishedRevision.PublishedFile.FullFileName}");
                    }
                    catch (RevisionFileNotFoundException exception)
                    {
                        ErrorFileNotFound(revisionSubmissionFolder, exception.Message);
                    }
                }
                else
                {
                    ErrorFileNotFound(revisionSubmissionFolder, $"Published file {publishedRevision.DocumentNumberForRevision} does not exist");
                }
            }

            // Add the Movement Record submission documents.
            PopulateSubmissionsMovementRecordDocuments(meeting, zipFile, currentUser);
        }

        /// <summary>
        /// Populates the Movement Record submission documents.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to use.</param>
        /// <param name="zipFile">The zip file to populate.</param>
        /// <param name="currentUser">The current <see cref="User"/>.</param>
        private void PopulateSubmissionsMovementRecordDocuments(Meeting meeting, DotNetZipWrapper zipFile, User currentUser)
        {
            // Fetch the change proposals for the movement record.
            var movementRecordController = new MovementRecordController(Logger, UnitOfWork);
            var changeProposals = movementRecordController.GetChangeProposalsForMovementRecord(meeting);
            foreach (var changeProposal in changeProposals)
            {
                // Determine location to store based on single/multi link.
                var changeProposalRevisionLocation = MeetingZipDirectoryStructure.SubmissionDirectoryNoRevisionsSingleLink;
                if (changeProposal.IsMultiDocumentChangeProposal)
                {
                    changeProposalRevisionLocation = MeetingZipDirectoryStructure.SubmissionDirectoryNoRevisionsMultiLink;
                }

                // Add each change proposal revision to the submissions folder.
                foreach (var changeProposalRevision in changeProposal.Revisions)
                {
                    if (changeProposalRevision.PublishedFile != null)
                    {
                        try
                        {
                            var changeProposalRevisionFileStream = _documentRevisionService.PublishedFileStream(changeProposalRevision, changeProposalRevision.PublishedFile, currentUser);
                            zipFile.AddFile(
                                changeProposalRevisionFileStream,
                                $@"{changeProposalRevisionLocation}\{changeProposalRevision.PublishedFile.FullFileName}");
                        }
                        catch (RevisionFileNotFoundException exception)
                        {
                            ErrorFileNotFound(changeProposalRevisionLocation, exception.Message);
                        }
                    }
                    else
                    {
                        ErrorFileNotFound(changeProposalRevisionLocation, $"Published file {changeProposalRevision.DocumentNumberForRevision} does not exist");
                    }
                }

                // Add each change proposal comment sheet revision to the submissions folder.
                foreach (var commentSheet in changeProposal.CommentSheets)
                {
                    foreach (var commentSheetRevision in commentSheet.Revisions)
                    {
                        var commentSheetRevisionLocation = MeetingZipDirectoryStructure.SubmissionDirectoryPreviousMeetingCommentSheets;

                        if (commentSheetRevision.PublishedFile != null)
                        {
                            try
                            {
                                var commentSheetRevisionFileStream = _documentRevisionService.PublishedFileStream(commentSheetRevision, commentSheetRevision.PublishedFile, currentUser);
                                zipFile.AddFile(
                                    commentSheetRevisionFileStream,
                                    $@"{commentSheetRevisionLocation}\{commentSheetRevision.PublishedFile.FullFileName}");
                            }
                            catch (RevisionFileNotFoundException exception)
                            {
                                ErrorFileNotFound(commentSheetRevisionLocation, exception.Message);
                            }
                        }
                        else
                        {
                            ErrorFileNotFound(commentSheetRevisionLocation, $"Published file {commentSheetRevision.DocumentNumberForRevision} does not exist");
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Writes the errors collected during the <see cref="Meeting"/> zip generation to a file located within the zip.
        /// </summary>
        /// <param name="zipFile">The <see cref="Meeting"/> zip file to insert the error file.</param>
        private void WriteOutErrors(DotNetZipWrapper zipFile)
        {
            // Generate content of error log.
            var stringBuilder = new StringBuilder();
            foreach (string line in _errorLogLines)
            {
                stringBuilder.AppendLine(line);
            }

            // Add to the zip file.
            zipFile.AddFileFromContent(stringBuilder.ToString(), "Error log.txt");
        }

        /// <summary>
        /// Adds an error to be written out to the <see cref="Meeting"/> zip file when a file cannot be found.
        /// </summary>
        /// <param name="filePath">The path to the file.</param>
        /// <param name="exceptionMessage">The <see cref="Exception"/> message.</param>
        private void ErrorFileNotFound(string filePath, string exceptionMessage)
        {
            var errorMessage = $"{exceptionMessage}. Unable to add file to path '{filePath}'";
            Logger.Warn(errorMessage);
            _errorLogLines.Add(errorMessage);
        }


        /// <summary>
        /// Returns the word document based on a meeting.
        /// </summary>
        /// <param name="id">A meeting Id</param>
        /// <returns>The Meeting Action Item status list Word document for the given meeting.</returns>
        [RequireInGroupWithPermission(Permission.DocumentsViewActionItemStatusList, "id", ResolverIdSource.MeetingId)]
        [RequireMeetingAgendaReleasability("id", ResolverIdSource.MeetingId)]
        public ActionResult GetActionItemStatusWordDocument(int id)
        {
            try
            {
                var meeting = GetRepository<Meeting>().Get(id);

                var actionItemStatusListDocument = GenerateActionItemStatusListDocument(meeting);

                return new FileStreamResult(
                    actionItemStatusListDocument.GetStream(),
                    "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
                {
                    FileDownloadName = actionItemStatusListDocument.DocumentName + ".docx"
                };
            }
            catch (EntityNotFoundException)
            {
                var errorView = new ErrorAlertView
                {
                    Title = "Meeting Not Found.",
                    Message = "No Meeting could be found."
                };
                return errorView.ErrorViewResult;
            }
        }

        /// <summary>
        /// Gets <see cref="BaseActionItem"/>s for the <see cref="Meeting"/>.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to lookup.</param>
        /// <returns>The <see cref="BaseActionItem"/>s for the <see cref="Meeting"/>.</returns>
        private IEnumerable<BaseActionItem> GetActionItemsForMeeting(Meeting meeting)
        {
            var actionItemsForMeeting = default(IEnumerable<BaseActionItem>);

            if (meeting.RecordOfMeeting == null)
            {
                actionItemsForMeeting = GetRepository<AgendaActionItem>()
                    .Get()
                    .Where(agendaActionItem => agendaActionItem.Meeting.Id == meeting.Id)
                    .OrderBy(agendaActionItem => agendaActionItem.Number);
            }
            else
            {
                actionItemsForMeeting = GetRepository<RecordActionItem>()
                    .Get()
                    .Where(recordActionItem => recordActionItem.Meeting.Id == meeting.Id)
                    .OrderBy(recordActionItem => recordActionItem.Number);
            }

            return actionItemsForMeeting;
        }

        private AiStatusListWordDocument GenerateActionItemStatusListDocument(Meeting meeting, bool withLinks = false)
        {
            var meetingActionItems = GetActionItemsForMeeting(meeting);

            var xmlDocument = GenerateXMLForActionList(meetingActionItems, meeting);

            return ActionItemDocumentFactory.GenerateStandardWordDocument(
                xmlDocument,
                meeting.Group,
                meeting.Releasability.DisplayName,
                GetCurrentUser(),
                UnitOfWork,
                withLinks);
        }

        private XDocument GenerateXMLForActionList(IEnumerable<BaseActionItem> actionItems, Meeting meeting)
        {
            XDocument Document = new XDocument();
            XElement ActionList = new XElement("ActionList");
            ActionList.SetAttributeValue("MeetingID", meeting.Id);
            ActionList.SetAttributeValue("MeetingNumber", meeting.Number);
            foreach (var actionItem in actionItems)
            {
                XElement AIXml = GenerateActionItemStatusDocumentXML(actionItem);
                ActionList.Add(AIXml);
            }

            Document.Add(ActionList);
            return Document;
        }

        private XElement GenerateActionItemStatusDocumentXML(BaseActionItem actionItem)
        {
            // Calculate action state.
            var actionItemState = actionItem.AcceptingResponses ? AgendaItemElementState.Open : AgendaItemElementState.Closed;
            var recordActionItem = actionItem as RecordActionItem;
            if (recordActionItem != null)
            {
                // A record action item, so use the state itself.
                actionItemState = recordActionItem.State;
            }

            XElement ActionItem = new XElement(
                "ActionItem",
                new XElement("Id", actionItem.Id),
                new XElement("Reference", actionItem.FormattedNumber),
                new XElement("MeetingRaised", actionItem.GetMeetingRaisedAt().Id),
                new XElement("ActionItemSub", actionItem.Id),
                new XElement("Description", actionItem.Description),
                new XElement("Deadline", actionItem.Deadline.ToString("dd-MMM-yyyy")),
                new XElement("SilenceProcedure", actionItem.SilentProcedure),
                new XElement("MeetingRaisedNumber", actionItem.GetMeetingRaisedAt().Number),
                new XElement("Status", actionItemState.ToString()));

            XElement Actionees = new XElement("Actionees");
            XElement exemptElement = new XElement("Exemptions");

            if (actionItem.IncludeAllActionees)
            {
                Actionees.Add(new XElement("Nation", "Nations and SCs"));
            }
            else
            {
                foreach (var actionee in actionItem.ExplicitlyIncludedActionees)
                {
                    Actionees.Add(new XElement("Nation", actionee.Abbreviation));
                }

                foreach (var actionee in actionItem.SelfExemptedActionees)
                {
                    exemptElement.Add(new XElement("Nation", actionee.Abbreviation));
                }
            }

            XElement Responses = new XElement("RecievedResponses");
            foreach (var response in actionItem.ActionItemResponses)
            {
                Responses.Add(GenerateResponseXml(response));
            }

            ActionItem.Add(Actionees);
            ActionItem.Add(Responses);
            ActionItem.Add(exemptElement);
            return ActionItem;
        }

        private XElement GenerateResponseXml(ActionItemResponse actionItemResponse)
        {
            XElement Response = new XElement(
                "Response",
                new XElement("Ntion", actionItemResponse.CreatedBy.GetParticipatingEntity().Abbreviation));
            Response.Add(new XElement("DocumentName", actionItemResponse.Revision.DocumentNumberForRevision));

            if (actionItemResponse.Revision.PublishedFile != null)
            {
                Response.Add(new XElement("FileName", actionItemResponse.Revision.PublishedFile.Name));
            }

            Response.Add(new XElement("Classification", actionItemResponse.Revision.Document.Classification.Name));
            Response.Add(new XElement("Releasability", actionItemResponse.Revision.Document.Releasability.DisplayName));
            Response.Add(new XElement("MeetingSubmitted", actionItemResponse.Meeting.Id));
            Response.Add(new XElement("Id", actionItemResponse.Id));
            return Response;
        }
    }
}
