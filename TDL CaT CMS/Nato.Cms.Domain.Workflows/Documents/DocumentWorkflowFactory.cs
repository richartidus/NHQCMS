using System;
using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Workflows.Documents
{
    public static class DocumentWorkflowFactory
    {
        public static IDocumentWorkflow GetDocumentWorkflow(
            ClientContext sharePointContext, UnitOfWork unitOfWork, ILogger logger, Document document)
        {
            var documentType = document.GetType().BaseType;

            if (documentType == typeof(ChangeProposal))
            {
                return new ChangeProposalWorkflow(sharePointContext, unitOfWork, logger, (ChangeProposal)document);
            }

            return new BaseDocumentWorkflow(sharePointContext, unitOfWork, logger, document);
        }
    }
}
