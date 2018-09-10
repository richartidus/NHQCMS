using System;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Workflows.Documents.Exceptions;

namespace Nato.Cms.Domain.Workflows.Documents
{
    /// <summary>
    /// Workflows for <see cref="ImsDocument"/>s.
    /// </summary>
    /// <remarks>AC/322 documents have their own <see cref="Ac322DocumentWorkflow"/>. They do not use this workflow.</remarks>
    public class ImsDocumentWorkflow : BaseDocumentWorkflow<ImsDocument>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ImsDocumentWorkflow"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="document"><see cref="ImsDocument"/> to work with.</param>
        /// <param name="documentRevisionService">Service to work with <see cref="Revision"/>s.</param>
        public ImsDocumentWorkflow(
            UnitOfWork unitOfWork,
            ImsDocument document,
            IDocumentRevisionService documentRevisionService)
            : base(unitOfWork, document, documentRevisionService)
        {
        }

        /// <summary>
        /// Checks that the <see cref="Ac322Document"/> is in a state to be published, then calls
        /// <see cref="BaseDocumentWorkflow{T}.Publish"/>.
        /// </summary>
        /// <param name="userPerformingAction"><see cref="User"/> publishing the document.</param>
        /// <returns>Created revision.</returns>
        /// <exception cref="PublishDraftHeaderLogoException">Thrown if document has a draft header logo.</exception>
        public override Revision Publish(User userPerformingAction)
        {
            var revisionToPublish = Document.GetUnpublishedRevision();

            if (revisionToPublish == null)
            {
                throw new NoDraftDocumentException("Document does not contain a draft revision.");
            }

            DocumentRevisionService.DraftPublish(revisionToPublish, userPerformingAction);

            revisionToPublish.SetToApproved(DateTime.Now);
            UnitOfWork.GetRepository<Revision>().Save(revisionToPublish);

            // Ensure any Silence / Comment Period has been closed.
            Document.ActionType = ImsDocumentActionType.None;
            Document.EndOfCommentOrSilence = null;
            UnitOfWork.GetRepository<ImsDocument>().Save(Document);

            return revisionToPublish;
        }
    }
}
