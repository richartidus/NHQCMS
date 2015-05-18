using System.Linq;
using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Workflows.Documents
{
    class ChangeProposalWorkflow : BaseDocumentWorkflow
    {
        private readonly ChangeProposal m_changeProposal;

        public ChangeProposalWorkflow(ClientContext sharePointContext, UnitOfWork unitOfWork, ILogger logger,
            ChangeProposal document)
            : base(sharePointContext, unitOfWork, logger, document)
        {
            m_changeProposal = document;
        }

        public override Revision Publish()
        {
            var publishedRevision = base.Publish();

            if (publishedRevision.RevisionNumber == 0)
            {
                var sectionB = UnitOfWork.GetRepository<Section>().Get(section => section.Name == "B").First();
                m_changeProposal.Movements.Add(new Movement(m_changeProposal, sectionB, publishedRevision.Meeting));

                UnitOfWork.GetRepository<ChangeProposal>().Save(m_changeProposal);
            }
            
            return publishedRevision;
        }
    }
}
