using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Workflows.Documents.Exceptions;

namespace Nato.Cms.Domain.Workflows.Documents
{
    /// <summary>
    /// Workflows for <see cref="Ac322Document"/>s.
    /// </summary>
    public class Ac322DocumentWorkflow : BaseDocumentWorkflow<Ac322Document>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322DocumentWorkflow"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        /// <param name="document"><see cref="Ac322Document"/> to work with.</param>
        /// <param name="documentRevisionService">Service to work with <see cref="Revision"/>s.</param>
        public Ac322DocumentWorkflow(
            UnitOfWork unitOfWork,
            Ac322Document document,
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
            // AC/322 documents cannot be published with a draft header.
            // Also need to null check because headers on uploaded documents cannot be enforced.
            if (Document.HeaderLogo != null && Document.HeaderLogo.DraftHeader)
            {
                throw new PublishDraftHeaderLogoException(Document);
            }

            return base.Publish(userPerformingAction);
        }
    }
}
