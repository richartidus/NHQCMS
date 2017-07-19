using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Workflows.Documents.Exceptions;

namespace Nato.Cms.Domain.Workflows.Documents
{
    /// <summary>
    /// Base work flow which all documents share.
    /// </summary>
    /// <typeparam name="T">Type of document to work on.</typeparam>
    public class BaseDocumentWorkflow<T> : IDocumentWorkflow
        where T : Document
    {
        /// <summary>
        /// Gets the document revision service.
        /// </summary>
        protected IDocumentRevisionService DocumentRevisionService { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseDocumentWorkflow{T}"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for database access.</param>
        /// <param name="document">The document the work flow is operating on.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        public BaseDocumentWorkflow(
            UnitOfWork unitOfWork,
            T document,
            IDocumentRevisionService documentRevisionService)
        {
            UnitOfWork = unitOfWork;
            Document = document;
            DocumentRevisionService = documentRevisionService;
        }

        /// <summary>
        /// Gets unit of Work to use for database access.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; }

        /// <summary>
        /// Gets the document the work flow is operating on.
        /// </summary>
        protected T Document { get; }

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
        /// <param name="userPerformingAction">The <see cref="User"/> performing the action.</param>
        /// <returns>The revision that has been published.</returns>
        /// <exception cref="NoDraftDocumentException">Thrown if a draft document does not contain a revision.</exception>
        public virtual Revision Publish(User userPerformingAction)
        {
            var revisionToPublish = Document.GetUnpublishedRevision();

            if (revisionToPublish == null)
            {
                throw new NoDraftDocumentException("Document does not contain a draft revision.");
            }

            DocumentRevisionService.DraftPublish(revisionToPublish, userPerformingAction);

            revisionToPublish.SetToApproved(DateTime.Now);

            UnitOfWork.GetRepository<Revision>().Save(revisionToPublish);

            return revisionToPublish;
        }
    }
}
