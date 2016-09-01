using System;
using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Logging;
using CmsUser = Nato.Cms.Domain.Models.User;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Service for handling document revisions in the CMS and SharePoint.
    /// </summary>
    public class DocumentRevisioner
    {
        /// <summary>
        /// The SharePoint connector to use for getting documents from SharePoint.
        /// </summary>
        private readonly DocumentSharePointConnector m_documentSharePointConnector;

        /// <summary>
        /// Unit of Work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Service for interacting with SharePoint files.
        /// </summary>
        private readonly IDocumentService _sharePointDocumentService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentRevisioner"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// <param name="sharePointContext">Context to run SharePoint operations with.</param>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="sharePointDocumentService">Service to use when interacting with SharePoint files.</param>
        public DocumentRevisioner(
            UnitOfWork unitOfWork,
            ClientContext sharePointContext,
            ILogger logger,
            IDocumentService sharePointDocumentService)
        {
            _unitOfWork = unitOfWork;
            _sharePointDocumentService = sharePointDocumentService;

            m_documentSharePointConnector = new DocumentSharePointConnector(sharePointContext, _unitOfWork, logger);
        }

        /// <summary>
        /// Creates a new revision of a document at the document groups current meeting.
        /// </summary>
        /// <param name="document">The document to work against.</param>
        /// <param name="classification">The classification of the new revision.</param>
        /// <param name="releasability">The releasability of the new revision.</param>
        /// <param name="author">The creator of the new revision.</param>
        /// <exception cref="CannotReviseDocumentException">Thrown if the document cannot be revised.</exception>
        public void NewRevisionAtCurrentMeeting(
            CapabilityTeamDocument document,
            Classification classification,
            Releasability releasability,
            CmsUser author)
        {
            var currentMeeting = GetCurrentMeeting(document);
            document.CheckIsRevisable(currentMeeting);

            var documentRepository = _unitOfWork.GetRepository<Document>();
            using (var transaction = documentRepository.BeginTransaction())
            {
                try
                {
                    var newRevision = document.NewRevision(currentMeeting, classification, releasability);
                    documentRepository.Save(document);

                    // Fetch the original published version, so that we can create a new revision draft from it.
                    var publishedRevision = document.GetLatestPublishedRevision();
                    var documentStream = _sharePointDocumentService.PublishedFileStream(publishedRevision, publishedRevision.PublishedOriginalFile, author);

                    m_documentSharePointConnector.CheckInDraft(
                        newRevision,
                        publishedRevision.PublishedOriginalFile.Type,
                        documentStream,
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
        /// Gets the current meeting for the document's group.
        /// </summary>
        /// <param name="document">The document to work against.</param>
        /// <returns>The current meeting for the documents group.</returns>
        /// <exception cref="CannotReviseDocumentException">Thrown if the group does not exist.</exception>
        private Meeting GetCurrentMeeting(CapabilityTeamDocument document)
        {
            var documentGroup = document.SubmittedTo() as CapabilityTeam;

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
