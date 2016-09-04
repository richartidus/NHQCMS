using Microsoft.SharePoint.Client;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Logging;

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
        /// <param name="sharePointContext">SharePoint context to initialise the work flow with.</param>
        /// <param name="unitOfWork">UnitOfWork to initialise the work flow with.</param>
        /// <param name="logger">Logger to initialise the work flow with.</param>
        /// <param name="document">The document the work flow is for.</param>
        /// <param name="sharePointDocumentService">Service to use when interacting with SharePoint files.</param>
        /// <returns>Work flow for the passed document.</returns>
        public static IDocumentWorkflow GetDocumentWorkflow(
            ClientContext sharePointContext,
            UnitOfWork unitOfWork,
            ILogger logger,
            Document document,
            IDocumentService sharePointDocumentService)
        {
            var documentType = document.GetType().BaseType;

            if (documentType == typeof(ChangeProposal))
            {
                return new ChangeProposalWorkflow(sharePointContext, unitOfWork, logger, (ChangeProposal)document, sharePointDocumentService);
            }
            else
            {
                return new BaseDocumentWorkflow(sharePointContext, unitOfWork, logger, document, sharePointDocumentService);
            }
        }
    }
}
