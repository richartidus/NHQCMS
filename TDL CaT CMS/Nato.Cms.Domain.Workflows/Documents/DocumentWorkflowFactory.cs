using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;

namespace Nato.Cms.Domain.Workflows.Documents
{
    /// <summary>
    /// Factory which returns the correct work flow for a document.
    /// </summary>
    public static class DocumentWorkflowFactory
    {
        /// <summary>
        /// Gets the work flow for the passed document.
        /// </summary>
        /// <param name="unitOfWork">UnitOfWork to initialise the work flow with.</param>
        /// <param name="document">The document the work flow is for.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        /// <returns>Work flow for the passed document.</returns>
        public static IDocumentWorkflow GetDocumentWorkflow(
            UnitOfWork unitOfWork,
            Document document,
            IDocumentRevisionService documentRevisionService)
        {
            var documentWorkflow = default(IDocumentWorkflow);
            var documentType = document.GetType().BaseType;

            if (documentType == typeof(ChangeProposal))
            {
                documentWorkflow = new ChangeProposalWorkflow(unitOfWork, (ChangeProposal)document, documentRevisionService);
            }
            else if (documentType == typeof(Ac322Document))
            {
                documentWorkflow = new Ac322DocumentWorkflow(unitOfWork, (Ac322Document)document, documentRevisionService);
            }

            // Any document based on ImsDocument should use the IMS workflow, so check the base type instead.
            else if (documentType.BaseType == typeof(ImsDocument))
            {
                documentWorkflow = new ImsDocumentWorkflow(unitOfWork, (ImsDocument)document, documentRevisionService);
            }
            else
            {
                documentWorkflow = new BaseDocumentWorkflow<Document>(unitOfWork, document, documentRevisionService);
            }

            return documentWorkflow;
        }
    }
}
