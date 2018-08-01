using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using CmsUser = Nato.Cms.Domain.Models.User;

namespace Nato.Cms.Domain.Services.DocumentService
{
    /// <summary>
    /// Service for handling document revisions in the CMS and SharePoint.
    /// </summary>
    public class DocumentRevisioner
    {
        /// <summary>
        /// Unit of Work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Document revision service.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Service for interaction with <see cref="Releasability"/> entities.
        /// </summary>
        private readonly IReleasabilityService _releasabilityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentRevisioner"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        /// <param name="releasabilityService">Service for interaction with <see cref="Releasability"/> entities.</param>
        public DocumentRevisioner(
            UnitOfWork unitOfWork,
            IDocumentRevisionService documentRevisionService,
            IReleasabilityService releasabilityService)
        {
            _unitOfWork = unitOfWork;
            _documentRevisionService = documentRevisionService;
            _releasabilityService = releasabilityService
                ?? throw new ArgumentNullException(nameof(releasabilityService), "Cannot be null.");
        }

        /// <summary>
        /// Create a new <see cref="Document"/> revision, based on the type of document.
        /// </summary>
        /// <param name="document">Document to create a <see cref="Revision"/> for.</param>
        /// <param name="classification">Classification to create the <see cref="Revision"/> with.</param>
        /// <param name="releasability">The releasability of the new revision.</param>
        /// <param name="author">The creator of the new revision.</param>
        public void NewRevision(Document document, Classification classification, Releasability releasability, CmsUser author)
        {
            if (document is GeneralDocument)
            {
                var generalDocument = document as GeneralDocument;
                NewGeneralDocumentRevision(generalDocument, classification, releasability, author);
            }
            else if (document is CapabilityTeamDocument)
            {
                var capabilityDocument = document as CapabilityTeamDocument;
                NewMeetingDocumentRevision(capabilityDocument, classification, releasability, author);
            }
            else
            {
                throw new InvalidDocumentTypeException("Document type does not support creation of revisions.");
            }
        }

        /// <summary>
        /// Create a new <see cref="GeneralDocument"/> revision.
        /// </summary>
        /// <param name="document">Document to create revision for.</param>
        /// <param name="classification">The classification to create the revision with.</param>
        /// <param name="releasability">The releasability to create the revision with.</param>
        /// <param name="author">The creator of the revision.</param>
        private void NewGeneralDocumentRevision(GeneralDocument document, Classification classification, Releasability releasability, CmsUser author)
        {
            var documentRepository = _unitOfWork.GetRepository<Document>();
            using (var transaction = documentRepository.BeginTransaction())
            {
                try
                {
                    if (classification.Name == Classification.PublicName)
                    {
                        releasability = _releasabilityService.GetNoneReleasability();
                    }
                    var newRevision = document.NewRevision(classification, releasability);
                    documentRepository.Save(document);

                    // Fetch the original published version, so that we can create a new revision draft from it.
                    var publishedRevision = document.GetLatestPublishedRevision();
                    var originalFile = publishedRevision.PublishedOriginalFile ?? publishedRevision.PublishedFile;
                    var originalFileStream = _documentRevisionService.PublishedFileStream(publishedRevision, originalFile, author);

                    // Check in the new version using the original published contents.
                    _documentRevisionService.DraftCheckIn(newRevision, originalFileStream, originalFile.Type, author, "New revision created.");
                    _unitOfWork.GetRepository<Revision>().Save(newRevision);

                    // Automatically check out to the author.
                    _documentRevisionService.DraftCheckOut(newRevision, author);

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
        /// Creates a new revision of a document at the document groups current meeting.
        /// </summary>
        /// <param name="document">The document to work against.</param>
        /// <param name="classification">The classification of the new revision.</param>
        /// <param name="releasability">The releasability of the new revision.</param>
        /// <param name="author">The creator of the new revision.</param>
        /// <exception cref="CannotReviseDocumentException">Thrown if the document cannot be revised.</exception>
        private void NewMeetingDocumentRevision(
            CapabilityTeamDocument document,
            Classification classification,
            Releasability releasability,
            CmsUser author)
        {
            var currentMeeting = GetCurrentMeeting(document);
            document.CheckIsRevisable();

            var documentRepository = _unitOfWork.GetRepository<Document>();
            using (var transaction = documentRepository.BeginTransaction())
            {
                try
                {
                    if (classification.Name == Classification.PublicName)
                    {
                        releasability = _releasabilityService.GetNoneReleasability();
                    }

                    var newRevision = document.NewRevision(currentMeeting, classification, releasability);
                    documentRepository.Save(document);

                    // Fetch the original published version, so that we can create a new revision draft from it.
                    var publishedRevision = document.GetLatestPublishedRevision();
                    var originalFile = publishedRevision.PublishedOriginalFile ?? publishedRevision.PublishedFile;
                    var originalFileStream = _documentRevisionService.PublishedFileStream(publishedRevision, originalFile, author);

                    // Check in the new version using the original published contents.
                    _documentRevisionService.DraftCheckIn(newRevision, originalFileStream, originalFile.Type, author, "New revision created.");
                    _unitOfWork.GetRepository<Revision>().Save(newRevision);

                    // Automatically check out to the author.
                    _documentRevisionService.DraftCheckOut(newRevision, author);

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
        private Meeting GetCurrentMeeting(Document document)
        {
            var documentGroup = document.Group;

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
