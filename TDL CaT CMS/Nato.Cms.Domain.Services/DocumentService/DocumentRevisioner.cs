using System;
using System.IO;
using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Exceptions;
using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Service for handling document revisions in the CMS and SharePoint.
    /// </summary>
    public class DocumentRevisioner
    {
        /// <summary>
        /// The document to work against.
        /// </summary>
        private readonly CapabilityTeamDocument m_document;

        /// <summary>
        /// The SharePoint connector to use for getting documents from SharePoint.
        /// </summary>
        private readonly DocumentSharePointConnector m_documentSharePointConnector;

        /// <summary>
        /// SharePoint context to use for SharePoint operations.
        /// </summary>
        private readonly ClientContext m_sharePointContext;

        /// <summary>
        /// Unit of Work to use for data access.
        /// </summary>
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// Creates a new instance of DocumentRevisioner for the passed document.
        /// </summary>
        /// <param name="document">The document to work against.</param>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// <param name="sharePointContext">Context to run SharePoint operations with.</param>
        /// <param name="logger">Logger to write log messages to.</param>
        public DocumentRevisioner(
            CapabilityTeamDocument document,
            UnitOfWork unitOfWork,
            ClientContext sharePointContext,
            ILogger logger)
        {
            m_document = document;
            m_unitOfWork = unitOfWork;
            m_sharePointContext = sharePointContext;

            m_documentSharePointConnector = new DocumentSharePointConnector(m_sharePointContext, m_unitOfWork, logger);
        }

        /// <summary>
        /// Creates a new revision of a document at the document groups current meeting.
        /// </summary>
        /// <exception cref="CannotReviseDocumentException">Thrown if the document cannot be revised.</exception>
        public void NewRevisionAtCurrentMeeting(
            Classification classification,
            Releasability releasability,
            Cms.Models.Domain.User author)
        {
            var currentMeeting = GetCurrentMeeting();
            CanReviseAtMeeting(currentMeeting);

            var documentRepository = m_unitOfWork.GetRepository<Document>();
            using (var transaction = documentRepository.BeginTransaction())
            {
                try
                {
                    var newRevision = m_document.NewRevision(currentMeeting, classification, releasability);
                    documentRepository.Save(m_document);

                    var latestDraftSharePointFile =
                        m_documentSharePointConnector.GetDraftRevisionFile(m_document.GetLatestRevision());

                    m_documentSharePointConnector.CheckInDraft(
                        newRevision,
                        GetFileTypeForSharePointFile(latestDraftSharePointFile),
                        GetStreamOfSharePointFile(latestDraftSharePointFile),
                        string.Empty,
                        author);

                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Returns the CMS file type of a provided SharePoint file
        /// </summary>
        /// <param name="sharePointFile">SharePoint file to get file type for</param>
        /// <returns>The found file type</returns>
        private FileType GetFileTypeForSharePointFile(File sharePointFile)
        {
            m_sharePointContext.Load(sharePointFile, file => file.Name);
            m_sharePointContext.ExecuteQuery();

            return m_unitOfWork.GetRepository<FileType>().GetFileTypeFromFileName(sharePointFile.Name);
        }

        /// <summary>
        /// Gets the stream of the document of a revision from SharePoint.
        /// </summary>
        /// <param name="sharePointFile">The file to get a stream of</param>
        /// <returns>Stream containing the file contents.</returns>
        private Stream GetStreamOfSharePointFile(File sharePointFile)
        {
            var latestDraftStream = sharePointFile.OpenBinaryStream();
            m_sharePointContext.ExecuteQuery();

            return latestDraftStream.Value;
        }

        /// <summary>
        /// Checks if the document can be revised at the passed meeting.
        /// </summary>
        /// <exception cref="CannotReviseDocumentException">Thrown if the document cannot be revised.</exception>
        private void CanReviseAtMeeting(Meeting meetingRaisedAt)
        {
            m_document.CheckIsRevisable(meetingRaisedAt);
        }

        /// <summary>
        /// Gets the current meeting for the document's group.
        /// </summary>
        /// <returns>The current meeting for the documents group.</returns>
        /// <exception cref="CannotReviseDocumentException">Thrown if the group does not exist.</exception>
        private Meeting GetCurrentMeeting()
        {
            var documentGroup = m_document.SubmittedTo() as CapabilityTeam;

            try
            {
                var currentMeeting = documentGroup.CurrentMeeting;
                return currentMeeting;
            }
            catch (NoCurrentMeetingException)
            {
                // Re-throw as a CannotRevise exception to make catching easier to handle in calling method.
                throw new CannotReviseDocumentException(
                    string.Format(
                        "{0} does not contain a current meeting to revise the document against.",
                        documentGroup.Name));
            }
        }
    }
}
