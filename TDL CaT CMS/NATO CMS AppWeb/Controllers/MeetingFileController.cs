using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using System.Xml.Linq;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common;
using Nato.Cms.Common.Logging;
using Nato.Cms.Common.WordAutomation.Archiving;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Services.WordDocumentGeneration;
using Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem;
using Nato.Cms.Domain.Services.WordDocumentGeneration.AgendaDocument;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Controllers
{
    public class MeetingFileController : CmsController
    {
        /// <summary>
        /// Contains each line of the error log file contained within the root of the .zip file.
        /// </summary>
        private List<string> ErrorLogLines = new List<string>();

        private UnitOfWork unitOfWork;

        /// <summary>
        /// Constructor with simple repository pattern.
        /// </summary>
        /// <param name="repository"></param>
        public MeetingFileController(
            ILogger logger, 
            UnitOfWork unitOfWork, 
            IMembershipService membershipService, 
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
            this.unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Generates the .zip containing all the documents for a Meeting.
        /// </summary>
        /// <param name="id">A Meeting Id.</param>
        /// <returns>The MemoryStream zip file which is directly downloaded to the user.</returns>
        [RequireGroupPermission(Permission.DocumentsViewAgenda, "id", GroupIdSource.MeetingId)]
        [EnforceManageMeetingReleasability("id")]
        public ActionResult GenerateMeetingZipFolder(int id)
        {
            var memoryStream = new MemoryStream();
            using (var zipFile = new DotNetZipWrapper())
            {
                GenerateFolderTree(zipFile);
                PopulateFolders(id, zipFile);
                WriteOutErrors(zipFile);
                zipFile.Save(memoryStream);
                memoryStream.Seek(0, SeekOrigin.Begin);
            }

            return new FileStreamResult(memoryStream, "application/zip")
            {
                FileDownloadName = GenerateDownloadName(id)
            };
        }

        /// <summary>
        /// Returns the word document based on a meeting.
        /// </summary>
        /// <param name="id">A meeting Id</param>
        /// <returns>The Meeting Action Item status list Word document for the given meeting.</returns>
        [RequireGroupPermission(Permission.DocumentsViewActionItemStatusList, "id", GroupIdSource.MeetingId)]
        [EnforceManageMeetingReleasability("id")]
        public ActionResult GetActionItemStatusWordDocument(int id)
        {
            AiStatusListWordDocument wordDoc = GenerateActionItemStatusWordDocument(id);
            return new FileStreamResult(
                wordDoc.GetStream(), 
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document")
            {
                FileDownloadName = wordDoc.DocumentName + ".docx"
            };
        }

        /// <summary>
        /// Contains methods which populate relevant folders within the .zip file.
        /// </summary>
        /// <param name="id">A Meeting Id for selecting the correct Document from the Database.</param>
        /// <param name="zipFile">The .zip file that is downloaded to the users machine.</param>
        private void PopulateFolders(int id, DotNetZipWrapper zipFile)
        {
            PopulateAgendaFolder(id, zipFile);
            PopulateActionItemStatusListFolder(id, zipFile);
            PopulateAgendaReferences(id, zipFile);
            PopulateMovementRecord(id, zipFile);
            PopulateMovementRecordDocuments(id, zipFile);
            PopulateSubmissions(id, zipFile);
        }

        private void PopulateMovementRecordDocuments(int id, DotNetZipWrapper zipFile)
        {
            var movementRecordController = new MovementRecordController(
                Logger, 
                UnitOfWork, 
                MembershipService, 
                ProfileService);
            var meeting = GetRepository<Meeting>().Get(id);
            var changeProposals = movementRecordController.GetChangeProposalsForMovementRecord(meeting);
            var documentSharePointConnector = new DocumentSharePointConnector(
                GetSharePointContext(), 
                UnitOfWork, 
                Logger);
            foreach (var changeProposal in changeProposals)
            {
                var revisionLocation = MeetingZipDirectoryStructure.SubmissionDirectory_SlDlcps;

                if (changeProposal.IsMultiDocumentChangeProposal)
                {
                    revisionLocation = MeetingZipDirectoryStructure.SubmissionDirectory_MLDlcps;
                }

                foreach (var revision in changeProposal.Revisions)
                {
                    try
                    {
                        var documentStream = documentSharePointConnector.GetRevisionStream(revision, GetCurrentUser());
                        var agendaLocationInZip = string.Format(
                            @"{0}\{1}", 
                            revisionLocation, 
                            revision.File.FullFileName);
                        zipFile.AddFile(documentStream, agendaLocationInZip);
                    }
                    catch (EntityNotFoundException)
                    {
                        // file not found, no need to do anything 
                    }
                    catch (RevisionFileNotFoundException exception)
                    {
                        Logger.Warn(
                            string.Format(
                                "Could not open revision {0}. SharePoint server error: {1}", 
                                id, 
                                exception.Message));
                    }
                }

                foreach (var commentSheet in changeProposal.CommentSheets)
                {
                    foreach (var revision in commentSheet.Revisions)
                    {
                        try
                        {
                            var documentStream = documentSharePointConnector.GetRevisionStream(
                                revision, 
                                GetCurrentUser());
                            var agendaLocationInZip = string.Format(
                                @"{0}\{1}", 
                                MeetingZipDirectoryStructure.SubmissionDirectory_Dcs, 
                                revision.File.FullFileName);
                            zipFile.AddFile(documentStream, agendaLocationInZip);
                        }
                        catch (EntityNotFoundException)
                        {
                            // file not found, no need to do anything 
                        }
                        catch (RevisionFileNotFoundException exception)
                        {
                            Logger.Warn(
                                string.Format(
                                    "Could not open revision {0}. SharePoint server error: {1}", 
                                    id, 
                                    exception.Message));
                        }
                    }
                }
            }
        }

        private void PopulateSubmissions(int id, DotNetZipWrapper zipFile)
        {
            var meetingActionItems = GetRepository<MeetingActionItem>().Get(mai => mai.Meeting.Id == id);
            var currentMeeting = GetRepository<Meeting>().Get(id);
            var responses = new List<ActionItemResponse>();

            foreach (var meetingActionItem in meetingActionItems)
            {
                responses.AddRange(
                    GetRepository<ActionItemResponse>()
                        .Get(response => response.MeetingActionItem.ActionItem.Id == meetingActionItem.ActionItem.Id)
                        .Where(mir => mir.ItemWasAddedAtSelectedOrPreviousMeeting(meetingActionItem.Meeting)));
            }

            // Get document from SharePoint
            foreach (var response in responses)
            {
                try
                {
                    string directory = FileLocationHelper.DetermineDocumentType(response, currentMeeting);
                    var documentSharePointConnector = new DocumentSharePointConnector(
                        GetSharePointContext(), 
                        UnitOfWork, 
                        Logger);
                    var documentStream = documentSharePointConnector.GetRevisionStream(
                        response.Revision, 
                        GetCurrentUser());

                    var file = new FileStreamResult(documentStream, response.Revision.File.Type.ContentType)
                    {
                        FileDownloadName = response.Revision.File.FullFileName
                    };

                    string agendaLocationInZip = string.Format(@"{0}\{1}", directory, file.FileDownloadName);
                    zipFile.AddFile(file.FileStream, agendaLocationInZip);
                }
                catch (EntityNotFoundException)
                {
                    // do nothing, file was not found.
                }
                catch (RevisionFileNotFoundException exception)
                {
                    Logger.Warn(
                        string.Format(
                            "Could not open revision {0}. SharePoint server error: {1}", 
                            id, 
                            exception.Message));
                }
            }
        }

        /// <summary>
        /// Populates the Agenda Movement Record with the Movement Record Word Document.
        /// </summary>
        /// <param name="id">The Id of a Meeting</param>
        /// <param name="zipFile"></param>
        private void PopulateMovementRecord(int id, DotNetZipWrapper zipFile)
        {
            var movementRecordController = new MovementRecordController(
                Logger, 
                UnitOfWork, 
                MembershipService, 
                ProfileService);
            var wordDoc = movementRecordController.GenerateMovementRecordWordDocument(id, true);
            string agendaLocationInZip = string.Format(
                @"{0}\{1}.docx", 
                MeetingZipDirectoryStructure.AgendaDirectory_MovementRecord, 
                wordDoc.DocumentName);
            zipFile.AddFile(wordDoc.GetStream(), agendaLocationInZip);
        }

        /// <summary>
        /// Once the <see cref="ErrorLogLines"/> has been populated, write out the 
        /// error .txt file to the .zip file.
        /// </summary>
        /// <param name="zipFile">To be downloaded to the user.</param>
        private void WriteOutErrors(DotNetZipWrapper zipFile)
        {
            var errors = ErrorLogLines.ToArray();
            var documentPath = "Error log.txt";
            var memoryStream = new MemoryStream();
            var sw = new StreamWriter(memoryStream);
            foreach (string line in errors)
            {
                sw.WriteLine(line + Environment.NewLine);
            }

            sw.Flush();
            memoryStream.Seek(0, SeekOrigin.Begin);
            zipFile.AddFile(memoryStream, documentPath);
        }

        /// <summary>
        /// Gets the References from SharePoint and adds them to the .zip file. 
        /// </summary>
        /// <param name="id">The Id of the Meeting.</param>
        /// <param name="zipFile">The zip file that is returned to the user.</param>
        private void PopulateAgendaReferences(int id, DotNetZipWrapper zipFile)
        {
            var references = GetRepository<AgendaReferences>().Get(ar => ar.AgendaItem.Section_Header.MeetingId == id);
            foreach (var reference in references)
            {
                try
                {
                    var wordDoc = GetDocumentFromSharepoint(reference.Revision);
                    string agendaLocationInZip = string.Format(
                        @"{0}\{1}", 
                        MeetingZipDirectoryStructure.ReferenceDirectory, 
                        reference.Revision.File.FullFileName);
                    zipFile.AddFile(wordDoc, agendaLocationInZip);
                }
                catch (RevisionFileNotFoundException ex)
                {
                    Logger.Log(ex.Message, LogEntry.LogType.Warn);
                    var error = new ZipFileErrorLogViewModel
                    {
                        ExceptionMessage = ex.Message, 
                        Path = "/References/"
                    };
                    ErrorLogger(error);
                }
            }
        }

        /// <summary>
        /// Writes any errors out to a text file within the root of the Zip file.
        /// </summary>
        /// <param name="zipFile">The .zip file that is downloaded to the user.</param>
        private void ErrorLogger(ZipFileErrorLogViewModel data)
        {
            var error = data.ExceptionMessage + ". Unable to add file to path " + data.Path;
            ErrorLogLines.Add(error);
        }

        private void PopulateAgendaFolder(int meetingId, DotNetZipWrapper zipFile)
        {
            var document = GetAgenda(meetingId);
            if (document != null)
            {
                document.SectionHeaders = GetAgendaSectionHeaders(meetingId).ToList();
                var meetingActionItem = GetRepository<MeetingActionItem>().Get(mai => mai.MeetingId == meetingId);
                AgendaWordDocument wordDoc = AgendaDocumentFactory.CreateStandardAgendaDocument(
                    document, 
                    GetReleasability(meetingId), 
                    meetingActionItem, 
                    true);
                string agendaLocationInZip = string.Format(
                    @"{0}\{1}.docx", 
                    MeetingZipDirectoryStructure.AgendaDirectory_Agenda, 
                    wordDoc.DocumentName);
                zipFile.AddFile(wordDoc.GetStream(), agendaLocationInZip);

                // Add Record of Meeting to the Zip file
                if (document.IsClosed)
                {
                    var meeting = GetRepository<Meeting>().Get(meetingId);
                    var wordDocument = AgendaDocumentFactory.CreateRecordOfMeetingWordDocument(
                        meeting, 
                        unitOfWork, 
                        true);
                    string reportLocationInZip = string.Format(
                        @"{0}\{1}.docx", 
                        MeetingZipDirectoryStructure.AgendaDirectory_Record, 
                        wordDocument.DocumentName);
                    zipFile.AddFile(wordDocument.GetStream(), reportLocationInZip);
                }
            }
        }

        private string GetReleasability(int meetingId)
        {
            var returnValue = default(string);

            var agendaReleasability = GetRepository<AgendaReleasability>().Get()
                .FirstOrDefault(ar => ar.Meeting.Id == meetingId);

            if (agendaReleasability == null)
            {
                returnValue = "NATO Only";
            }
            else
            {
                returnValue = agendaReleasability.Releasability.DisplayName;
            }

            return returnValue;
        }

        private void PopulateActionItemStatusListFolder(int meetingId, DotNetZipWrapper zipFile)
        {
            AiStatusListWordDocument wordDoc = GenerateActionItemStatusWordDocument(meetingId, true);
            if (wordDoc != null)
            {
                string aiStatusLocationInZip = string.Format(
                    @"{0}\{1}.docx", 
                    MeetingZipDirectoryStructure.AgendaDirectory_ActionItemList, 
                    wordDoc.DocumentName);
                zipFile.AddFile(wordDoc.GetStream(), aiStatusLocationInZip);
            }
        }

        private AiStatusListWordDocument GenerateActionItemStatusWordDocument(int meetingId, bool withLinks = false)
        {
            var meeting = GetRepository<Meeting>().Get(m => m.Id == meetingId).FirstOrDefault();
            var meetingActionItems = GetActionItemsForMeeting(meetingId);
            var xmlDocument = GenerateXMLForActionList(meetingActionItems, meeting);
            var documentSharePointConnector = new DocumentSharePointConnector(
                GetSharePointContext(), 
                UnitOfWork, 
                Logger);

            AiStatusListWordDocument wordDoc = ActionItemDocumentFactory.GenerateStandardWordDocument(
                xmlDocument, 
                meeting.Group, 
                GetReleasability(meetingId), 
                documentSharePointConnector, 
                GetCurrentUser(), 
                unitOfWork, 
                withLinks);
            return wordDoc;
        }

        /// <summary>
        /// Gets action items for the meeting
        /// </summary>
        /// <param name="meetingId"></param>
        /// <returns></returns>
        private IEnumerable<MeetingActionItem> GetActionItemsForMeeting(int meetingId)
        {
            var meetingHasRecord = GetRepository<Report>().Get(r => r.MeetingId == meetingId).Any();
            var meetingActionItems =
                GetRepository<MeetingActionItem>()
                    .Get(mai => mai.Meeting.Id == meetingId && ((mai.AgendaItemId == null) == meetingHasRecord));

            return meetingActionItems;
        }

        private XDocument GenerateXMLForActionList(IEnumerable<MeetingActionItem> meetingActionItems, Meeting meeting)
        {
            XDocument Document = new XDocument();
            XElement ActionList = new XElement("ActionList");
            ActionList.SetAttributeValue("MeetingID", meeting.Id);
            ActionList.SetAttributeValue("MeetingNumber", meeting.Number);
            foreach (var actionItem in meetingActionItems)
            {
                XElement AIXml = GenerateActionItemStatusDocumentXML(actionItem);
                ActionList.Add(AIXml);
            }

            Document.Add(ActionList);
            return Document;
        }

        private XElement GenerateActionItemStatusDocumentXML(MeetingActionItem meetingActionItem)
        {
            XElement ActionItem = new XElement(
                "ActionItem", 
                new XElement("Id", meetingActionItem.Id), 
                new XElement(
                    "Reference", 
                    string.Format(
                        "{0:D2}/{1:D2}", 
                        meetingActionItem.IntroducedAtMeeting.Number, 
                        meetingActionItem.ActionItem.ActionItemNumber)), 
                new XElement("MeetingRaised", meetingActionItem.ActionItem.MeetingId), 
                new XElement("ActionItemSub", meetingActionItem.Id), 
                new XElement("Description", meetingActionItem.Description), 
                new XElement("Deadline", meetingActionItem.Deadline.ToString("dd-MMM-yyyy")), 
                new XElement("SilenceProcedure", meetingActionItem.SilenceProcedure), 
                new XElement("MeetingRaisedNumber", meetingActionItem.ActionItem.Meeting.Number), 
                new XElement("Status", meetingActionItem.OpenClosed ? "Open" : "Closed")
                );

            XElement Actionees = new XElement("Actionees");
            XElement exemptElement = new XElement("Exemptions");

            if (meetingActionItem.All == true)
            {
                Actionees.Add(new XElement("Nation", "Nations and SCs"));
            }
            else
            {
                var includedNations = GetRepository<ActionItemNations>()
                    .Get(ain => ain.MeetingActionItemId == meetingActionItem.Id);

                foreach (var nation in includedNations)
                {
                    if (nation.IsIncluded == true)
                    {
                        Actionees.Add(new XElement("Nation", nation.DocumentOwner.Abbreviation));
                    }
                    else
                    {
                        exemptElement.Add(new XElement("Nation", nation.DocumentOwner.Abbreviation));
                    }
                }
            }

            XElement Responses = new XElement("RecievedResponses");
            var responses = GetRepository<ActionItemResponse>()
                .Get(response => response.MeetingActionItem.ActionItem.Id == meetingActionItem.ActionItem.Id)
                .Where(mir => mir.ItemWasAddedAtSelectedOrPreviousMeeting(meetingActionItem.Meeting));
            foreach (var response in responses)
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
                new XElement("Ntion", actionItemResponse.User.GetParticipatingEntity().Abbreviation));
            Response.Add(new XElement("DocumentName", actionItemResponse.Revision.DocumentNumberForRevision));
            Response.Add(new XElement("FileName", actionItemResponse.Revision.File.Name));
            Response.Add(new XElement("Classification", actionItemResponse.Revision.Document.Classification.Name));
            Response.Add(new XElement("Releasability", actionItemResponse.Revision.Document.Releasability.DisplayName));
            Response.Add(new XElement("MeetingSubmitted", actionItemResponse.IntroducedAtMeeting.Id));
            Response.Add(new XElement("Id", actionItemResponse.Id));
            return Response;
        }

        /// <summary>
        /// Gets the Agenda for a Meeting.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        private Agenda GetAgenda(int id)
        {
            return GetRepository<Agenda>()
                .Get(a => a.MeetingId == id).FirstOrDefault();
        }

        /// <summary>
        /// Gets an Agenda from the database where the Agenda is for the given Meeting.
        /// </summary>
        private IEnumerable<SectionHeader> GetAgendaSectionHeaders(int meetingId)
        {
            return GetRepository<SectionHeader>()
                .Get(sh => sh.MeetingId == meetingId);
        }

        private Report GetRecordOfMeeting(int meetingId)
        {
            return GetRepository<Report>().Get(r => r.MeetingId == meetingId).FirstOrDefault();
        }

        /// <summary>
        /// Generate the name of the .zip based on the Meeting.
        /// </summary>
        /// <param name="meetingId"></param>
        /// <returns>The full name of the .zip file including the .zip file type.</returns>
        private string GenerateDownloadName(int meetingId)
        {
            var meeting = GetRepository<Meeting>()
                .Get(m => m.Id == meetingId)
                .FirstOrDefault();
            return NumberOrdinal.Ordinal(meeting.Number) + " " + meeting.Group.Name + " Meeting " + ".zip";
        }

        /// <summary>
        /// Creates the file structure for the meeting .zip download first so that documents can be 
        /// placed into the folders via the <see cref="DotNetZipWrapper"/>.
        /// </summary>
        /// <param name="zipFile">Passed by reference.</param>
        private void GenerateFolderTree(DotNetZipWrapper zipFile)
        {
            // Create Agenda directories.
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.AgendaDirectory);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.AgendaDirectory_Agenda);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.AgendaDirectory_ActionItemList);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.AgendaDirectory_MovementRecord);

            // Create Reference Directory.
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.ReferenceDirectory);

            // Create Submission directories.
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_SlDlcps);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_MLDlcps);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_Dcs);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_Wps);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_Ips);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_Presentations);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_Documents);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_DLCPsNoRevisions);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_OldCommentSheets);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory_Default);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.DLCPsNoRevisions_SL);
            zipFile.CreateDirectory(MeetingZipDirectoryStructure.DLCPsNoRevisions_ML);
        }

        /// <summary>
        /// Used for getting documents from the SharePoint server.
        /// </summary>
        /// <param name="revision">The Document Revision that is stored within the CMS database.</param>
        /// <returns>A Stream containing the Word Document.</returns>
        private Stream GetDocumentFromSharepoint(Revision revision)
        {
            var document = default(Stream);
            try
            {
                var documentSharePointConnector = new DocumentSharePointConnector(
                    GetSharePointContext(), 
                    UnitOfWork, 
                    Logger);
                document = documentSharePointConnector.GetRevisionStream(revision, GetCurrentUser());
            }
            catch (RevisionFileNotFoundException)
            {
                throw;
            }

            return document;
        }
    }
}
