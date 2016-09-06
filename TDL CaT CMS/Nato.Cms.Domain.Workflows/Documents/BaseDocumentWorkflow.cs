using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Workflows.Documents.Exceptions;
using CmsUser = Nato.Cms.Domain.Models.User;


namespace Nato.Cms.Domain.Workflows.Documents
{
    /// <summary>
    /// Base work flow which all documents share.
    /// </summary>
    public class BaseDocumentWorkflow : IDocumentWorkflow
    {
        /// <summary>
        /// The document the work flow is operating on.
        /// </summary>
        private readonly Document _document;

        /// <summary>
        /// Document revision service.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseDocumentWorkflow"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for database access.</param>
        /// <param name="document">The document the work flow is operating on.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        public BaseDocumentWorkflow(
            UnitOfWork unitOfWork,
            Document document,
            IDocumentRevisionService documentRevisionService)
        {
            UnitOfWork = unitOfWork;
            _document = document;
            _documentRevisionService = documentRevisionService;
        }

        /// <summary>
        /// Gets unit of Work to use for database access.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; }

        /// <summary>
        /// Publishes a documents revision.
        /// Gets the draft document.
        /// Checks to see if it is null.
        /// The draft is published to Share Point.
        /// The published file is then converted to PDF.
        /// The <see cref="RevisionStatus"/> is then set to Approved.
        /// The published date of the draft document is then set to now.
        /// The <see cref="Revision"/> is then saved.
        /// </summary>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        /// <returns>The revision that has been published.</returns>
        /// <exception cref="NoDraftDocumentException">Thrown if a draft document does not contain a revision.</exception>
        public virtual Revision Publish(CmsUser userPerformingAction)
        {
            var revisionToPublish = _document.GetUnpublishedRevision();

            if (revisionToPublish == null)
            {
                throw new NoDraftDocumentException("Document does not contain a draft revision.");
            }

            _documentRevisionService.DraftPublish(revisionToPublish, userPerformingAction);

            revisionToPublish.SetToApproved(DateTime.Now);

            UnitOfWork.GetRepository<Revision>().Save(revisionToPublish);

            return revisionToPublish;
        }
    }
}
