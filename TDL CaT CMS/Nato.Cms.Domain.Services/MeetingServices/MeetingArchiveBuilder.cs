using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.Archiving;
using Nato.Cms.Domain.Services.DocumentService.Exceptions;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.WordDocumentGeneration;
using Nato.Cms.Domain.Services.WordDocumentGeneration.MovementRecord;
using Nato.Cms.Logging;

namespace Nato.Cms.Domain.Services.MeetingServices
{
    /// <summary>
    /// Builder to create a ZIP archive for a <see cref="Meeting"/>.
    /// </summary>
    internal class MeetingArchiveBuilder : IDisposable
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Factory to use when working with Movement Records.
        /// </summary>
        private readonly MovementRecordFactory _movementRecordFactory;

        /// <summary>
        /// Service to use when working with <see cref="Revision"/>s.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Logger to write messages to.
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// <see cref="User"/> that is building the archive.
        /// </summary>
        private User _buildingUser;

        /// <summary>
        /// <see cref="Meeting"/> to build the archive for.
        /// </summary>
        private Meeting _meeting;

        /// <summary>
        /// Archive stream to write to.
        /// </summary>
        private IZipOutputStream _zipOutputStream;

        /// <summary>
        /// Writer to write error logs to.
        /// </summary>
        /// <remarks>These logs are added to the archive as a text file at the end.</remarks>
        private TextWriter _errorLogWriter;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingArchiveBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="movementRecordFactory">Factory to use when working with Movement Records.</param>
        /// <param name="documentRevisionService">Service to use when working with <see cref="Revision"/>s.</param>
        /// <param name="logger">Logger to write messages to.</param>
        public MeetingArchiveBuilder(
            UnitOfWork unitOfWork,
            MovementRecordFactory movementRecordFactory,
            IDocumentRevisionService documentRevisionService,
            ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _movementRecordFactory = movementRecordFactory;
            _documentRevisionService = documentRevisionService;
            _logger = logger;
        }

        /// <summary>
        /// Set the <see cref="User"/> which is building the archive.
        /// </summary>
        /// <param name="buildingUser">User that is calling the build.</param>
        /// <returns>This builder.</returns>
        public MeetingArchiveBuilder SetBuildingUser(User buildingUser)
        {
            _buildingUser = buildingUser;
            return this;
        }

        /// <summary>
        /// Set the <see cref="Meeting"/> to generate the archive for.
        /// </summary>
        /// <param name="meeting"><see cref="Meeting"/> to generate the archive for.</param>
        /// <returns>This builder.</returns>
        public MeetingArchiveBuilder SetMeeting(Meeting meeting)
        {
            _meeting = meeting;
            return this;
        }

        /// <summary>
        /// Set the ZIP stream to write files to.
        /// </summary>
        /// <param name="zipOutputStream">Stream to write files to.</param>
        /// <returns>This builder.</returns>
        public MeetingArchiveBuilder SetZipOutputStream(IZipOutputStream zipOutputStream)
        {
            _zipOutputStream = zipOutputStream;
            return this;
        }

        /// <summary>
        /// Generate the archive and write it to the stream.
        /// </summary>
        /// <remarks>The stream is written to as each file is compressed.</remarks>
        public void Build()
        {
            using (var errorLogStream = new MemoryStream())
            using (_errorLogWriter = new StreamWriter(errorLogStream))
            {
                // Populate the folders.
                PopulateAgendaFolder();
                PopulateReferencesFolder();
                PopulateSubmissionsFolder();

                // Write out the error log file.
                _errorLogWriter.Flush();
                _zipOutputStream.AddFile(errorLogStream, "Error Log.txt");
            }
        }

        /// <summary>
        /// Populate the Agenda folder.
        /// </summary>
        private void PopulateAgendaFolder()
        {
            // Create Agenda directories.
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.AgendaDirectory);
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.AgendaDirectoryAgenda);
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.AgendaDirectoryRecordOfMeeting);
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.AgendaDirectoryActionItemStatusList);
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.AgendaDirectoryMovementRecord);

            // Do we have a Meeting Agenda?
            if (_meeting.Agenda != null)
            {
                // Generate and add the Meeting Agenda document.
                var agendaDocument = MeetingDocumentFactory.CreateAgendaWordDocument(_meeting, true);
                _zipOutputStream.AddFile(
                    agendaDocument.GetStream(),
                    $@"{MeetingZipDirectoryStructure.AgendaDirectoryAgenda}\{agendaDocument.DocumentName}.docx");

                // Do we also have a Record of Meeting?
                if (_meeting.RecordOfMeeting != null)
                {
                    // Generate and add the Record of Meeting document.
                    var recordOfMeetingDocument = MeetingDocumentFactory.CreateRecordOfMeetingWordDocument(_meeting, true);
                    _zipOutputStream.AddFile(
                        recordOfMeetingDocument.GetStream(),
                        $@"{MeetingZipDirectoryStructure.AgendaDirectoryRecordOfMeeting}\{recordOfMeetingDocument.DocumentName}.docx");
                }
            }

            // Generate and add the Action Item Status List document.
            var meetingActionItems = GetActionItemsForMeeting(_meeting);
            var actionItemStatusListDocument = MeetingDocumentFactory.CreateActionItemStatusListWordDocument(_meeting, meetingActionItems, true);
            if (actionItemStatusListDocument != null)
            {
                _zipOutputStream.AddFile(
                    actionItemStatusListDocument.GetStream(),
                    $@"{MeetingZipDirectoryStructure.AgendaDirectoryActionItemStatusList}\{actionItemStatusListDocument.DocumentName}.docx");
            }

            // Generate and add the Movment Record document.
            var movementRecordModel = _movementRecordFactory.GenerateModel(_meeting);
            var movementRecordDocument = MeetingDocumentFactory.CreateMovementRecordWordDocument(movementRecordModel, true);
            _zipOutputStream.AddFile(
                movementRecordDocument.GetStream(),
                $@"{MeetingZipDirectoryStructure.AgendaDirectoryMovementRecord}\{movementRecordDocument.DocumentName}.docx");
        }

        /// <summary>
        /// Populate the References folder.
        /// </summary>
        private void PopulateReferencesFolder()
        {
            // Create Reference directories.
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.ReferenceDirectory);

            // Do we have a Meeting Agenda?
            if (_meeting.Agenda != null)
            {
                // For each section header...
                foreach (var agendaSectionHeader in _meeting.Agenda.AgendaSectionHeaders.OrderBy(s => s.Position))
                {
                    // For each agenda item...
                    foreach (var agendaItem in agendaSectionHeader.AgendaAgendaItems.OrderBy(a => a.Position))
                    {
                        // Do we have any references for the agenda item?
                        if (agendaItem.AgendaReferences.Any())
                        {
                            // Create the reference folder for the agenda item.
                            var referenceFolder = $@"{MeetingZipDirectoryStructure.ReferenceDirectory}\{agendaSectionHeader.Position}_{agendaItem.Position} {agendaItem.Name}";
                            _zipOutputStream.CreateDirectory(referenceFolder);

                            // Add each agenda item reference to the zip file.
                            foreach (var reference in agendaItem.AgendaReferences.OrderBy(r => r.Position))
                            {
                                if (reference.Revision.PublishedFile != null)
                                {
                                    AddRevisionToZip(referenceFolder, reference.Revision);
                                }
                                else
                                {
                                    ErrorFileNotFound(referenceFolder, $"Published file {reference.Revision.DocumentName} does not exist");
                                }
                            }
                        }
                    }
                }

                // For each action item....
                foreach (var actionItem in GetActionItemsForMeeting())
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
                            AddRevisionToZip(referenceResponseLocation, response.Revision);
                        }
                        else
                        {
                            ErrorFileNotFound(referenceResponseLocation, $"Published file {response.Revision.DocumentName} does not exist");
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Populate the Submissions folder.
        /// </summary>
        private void PopulateSubmissionsFolder()
        {
            // Create Submission directories.
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectory);
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectorySingleLinkChangeProposals);
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryMultiLinkChangeProposals);
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryChangeProposalCommentSheets);
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryWorkingPapers);
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryInformationPapers);
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryPresentations);
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryDocuments);
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryNoRevisions);
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryNoRevisionsSingleLink);
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryNoRevisionsMultiLink);
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryPreviousMeetingCommentSheets);
            _zipOutputStream.CreateDirectory(MeetingZipDirectoryStructure.SubmissionDirectoryOther);

            // Add each published revisions from this meeting.
            var documentsForGroup = _unitOfWork.GetRepository<CapabilityTeamDocument>().Get().Where(document => document.Group.Id == _meeting.Group.Id);
            foreach (var publishedRevision in documentsForGroup.SelectMany(document => document.GetPublishedRevisions(_meeting)))
            {
                // Determine where to locate the revision within the submissions folder.
                var revisionSubmissionFolder = FileLocationHelper.DetermineSubmissionFolder(publishedRevision);

                // Add the revision file to the submissions folder.
                if (publishedRevision.PublishedFile != null)
                {
                    try
                    {
                        AddRevisionToZip(revisionSubmissionFolder, publishedRevision);
                    }
                    catch (RevisionFileNotFoundException exception)
                    {
                        ErrorFileNotFound(revisionSubmissionFolder, exception.Message);
                    }
                }
                else
                {
                    ErrorFileNotFound(revisionSubmissionFolder, $"Published file {publishedRevision.DocumentName} does not exist");
                }
            }

            // Add the Movement Record submission documents.
            PopulateSubmissionsMovementRecordDocuments();
        }

        /// <summary>
        /// Populates the Movement Record submission documents.
        /// </summary>
        private void PopulateSubmissionsMovementRecordDocuments()
        {
            var movementRecord = _movementRecordFactory.GenerateModel(_meeting);

            // Default locations for documents.
            var singleLinkLocation = MeetingZipDirectoryStructure.SubmissionDirectoryNoRevisionsSingleLink;
            var multiLinkLocation = MeetingZipDirectoryStructure.SubmissionDirectoryNoRevisionsMultiLink;
            var commentSheetLocation = MeetingZipDirectoryStructure.SubmissionDirectoryPreviousMeetingCommentSheets;

            // Fetch the change proposals/comment sheets for the Single Document records.
            foreach (var configurationItemRecord in movementRecord.SingleLinks)
            {
                // For each change proposal...
                foreach (var singleLinkChangeProposalRecord in configurationItemRecord.ChangeProposals)
                {
                    // Add the change proposal.
                    if (singleLinkChangeProposalRecord.ChangeProposalRevision.PublishedFile != null)
                    {
                        try
                        {
                            AddRevisionToZip(singleLinkLocation, singleLinkChangeProposalRecord.ChangeProposalRevision);
                        }
                        catch (RevisionFileNotFoundException exception)
                        {
                            ErrorFileNotFound(singleLinkLocation, exception.Message);
                        }
                    }
                    else
                    {
                        ErrorFileNotFound(singleLinkLocation, $"Published file {singleLinkChangeProposalRecord.ChangeProposalRevision.DocumentName} does not exist");
                    }

                    // For each comment sheet....
                    foreach (var singleLinkCommentSheetRevision in singleLinkChangeProposalRecord.CommentSheetsRevision(_meeting))
                    {
                        // Add the comment sheet.
                        if (singleLinkCommentSheetRevision.PublishedFile != null)
                        {
                            try
                            {
                                AddRevisionToZip(commentSheetLocation, singleLinkCommentSheetRevision);
                            }
                            catch (RevisionFileNotFoundException exception)
                            {
                                ErrorFileNotFound(commentSheetLocation, exception.Message);
                            }
                        }
                        else
                        {
                            ErrorFileNotFound(commentSheetLocation, $"Published file {singleLinkCommentSheetRevision.DocumentName} does not exist");
                        }
                    }
                }
            }

            // Fetch the change proposals/comment sheets for the Multi Document records.
            foreach (var multiLinkGroup in movementRecord.MultiLinks)
            {
                // For each change proposal...
                foreach (var multiLinkChangeProposalRecord in multiLinkGroup.ChangeProposals)
                {
                    // Add the change proposal.
                    if (multiLinkChangeProposalRecord.ChangeProposalRevision.PublishedFile != null)
                    {
                        try
                        {
                            AddRevisionToZip(multiLinkLocation, multiLinkChangeProposalRecord.ChangeProposalRevision);
                        }
                        catch (RevisionFileNotFoundException exception)
                        {
                            ErrorFileNotFound(multiLinkLocation, exception.Message);
                        }
                    }
                    else
                    {
                        ErrorFileNotFound(multiLinkLocation, $"Published file {multiLinkChangeProposalRecord.ChangeProposalRevision.DocumentName} does not exist");
                    }
                }

                // For each comment sheet....
                foreach (var multiLinkCommentSheetRevision in multiLinkGroup.CommentSheetsRevision(_meeting))
                {
                    // Add the comment sheet.
                    if (multiLinkCommentSheetRevision.PublishedFile != null)
                    {
                        try
                        {
                            AddRevisionToZip(commentSheetLocation, multiLinkCommentSheetRevision);
                        }
                        catch (RevisionFileNotFoundException exception)
                        {
                            ErrorFileNotFound(commentSheetLocation, exception.Message);
                        }
                    }
                    else
                    {
                        ErrorFileNotFound(commentSheetLocation, $"Published file {multiLinkCommentSheetRevision.DocumentName} does not exist");
                    }
                }
            }
        }

        /// <summary>
        /// Adds an error to be written out to the <see cref="Meeting"/> zip file when a file cannot be found.
        /// </summary>
        /// <param name="filePath">The path to the file.</param>
        /// <param name="exceptionMessage">The <see cref="Exception"/> message.</param>
        private void ErrorFileNotFound(string filePath, string exceptionMessage)
        {
            var errorMessage = $"{exceptionMessage}. Unable to add file to path '{filePath}'";
            _logger.Warn(errorMessage);
            _errorLogWriter.WriteLine(errorMessage);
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
                actionItemsForMeeting = _unitOfWork.GetRepository<AgendaActionItem>()
                    .Get()
                    .Where(agendaActionItem => agendaActionItem.Meeting.Id == meeting.Id)
                    .OrderBy(agendaActionItem => agendaActionItem.Number);
            }
            else
            {
                actionItemsForMeeting = _unitOfWork.GetRepository<RecordActionItem>()
                    .Get()
                    .Where(recordActionItem => recordActionItem.Meeting.Id == meeting.Id)
                    .OrderBy(recordActionItem => recordActionItem.Number);
            }

            return actionItemsForMeeting;
        }

        /// <summary>
        /// Adds a revision to a ZIP file.
        /// </summary>
        /// <param name="referenceFolder">Folder within the ZIP to place the revision in.</param>
        /// <param name="revision">Revision to add to the ZIP.</param>
        private void AddRevisionToZip(string referenceFolder, Revision revision)
        {
            try
            {
                using (var referenceRevisionFileStream = _documentRevisionService.PublishedFileStream(revision, revision.PublishedFile, _buildingUser))
                {
                    _zipOutputStream.AddFile(referenceRevisionFileStream, $@"{referenceFolder}\{revision.PublishedFile.FullFileName}");
                }
            }
            catch (RevisionFileNotFoundException exception)
            {
                ErrorFileNotFound(referenceFolder, exception.Message);
            }
        }

        /// <summary>
        /// Gets <see cref="BaseActionItem"/>s for the <see cref="Meeting"/>.
        /// </summary>
        /// <returns>The <see cref="BaseActionItem"/>s for the <see cref="Meeting"/>.</returns>
        private IEnumerable<BaseActionItem> GetActionItemsForMeeting()
        {
            var actionItemsForMeeting = default(IEnumerable<BaseActionItem>);

            if (_meeting.RecordOfMeeting == null)
            {
                actionItemsForMeeting = _unitOfWork.GetRepository<AgendaActionItem>()
                    .Get()
                    .Where(agendaActionItem => agendaActionItem.Meeting.Id == _meeting.Id)
                    .OrderBy(agendaActionItem => agendaActionItem.Number);
            }
            else
            {
                actionItemsForMeeting = _unitOfWork.GetRepository<RecordActionItem>()
                    .Get()
                    .Where(recordActionItem => recordActionItem.Meeting.Id == _meeting.Id)
                    .OrderBy(recordActionItem => recordActionItem.Number);
            }

            return actionItemsForMeeting;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _errorLogWriter.Dispose();
            }
        }
    }
}
