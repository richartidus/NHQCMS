using System.Linq;
using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Domain.Workflows.Documents
{
    /// <summary>
    /// Work flow used by change proposal documents.
    /// </summary>
    class ChangeProposalWorkflow : BaseDocumentWorkflow
    {
        /// <summary>
        /// The change proposal the work flow is for.
        /// </summary>
        private readonly ChangeProposal m_changeProposal;

        /// <summary>
        /// Creates a work flow for change proposal documents.
        /// </summary>
        /// <param name="sharePointContext">SharePoint context to use for SharePoint operations.</param>
        /// <param name="unitOfWork">Unit of Work to use for database access.</param>
        /// <param name="logger">Logger to use for writing log messages.</param>
        /// <param name="changeProposal">The document the work flow is operating on.</param>
        public ChangeProposalWorkflow(
            ClientContext sharePointContext, UnitOfWork unitOfWork, ILogger logger, ChangeProposal changeProposal)
            : base(sharePointContext, unitOfWork, logger, changeProposal)
        {
            m_changeProposal = changeProposal;
        }

        /// <summary>
        /// Publishes the Change Proposal and moves it to section B if it is revision 0.
        /// </summary>
        /// <returns>The publish Change Proposal.</returns>
        public override Revision Publish()
        {
            var publishedRevision = base.Publish();

            if (publishedRevision.IsInitialRevision)
            {
                MoveToSectionB(publishedRevision.Meeting);
            }

            AddToActiveVotingPeriod(publishedRevision);

            return publishedRevision;
        }

        private void AddToActiveVotingPeriod(Revision publishedRevision)
        {
            var activeVotingPeriod = UnitOfWork.GetRepository<VotingPeriod>().Get(period =>
                period.Meeting.Id == publishedRevision.Meeting.Id).FirstOrDefault();
            if (activeVotingPeriod != null)
            {
                var votingLink = new DocumentVotingLink(publishedRevision.Id, activeVotingPeriod.Id,
                    activeVotingPeriod.PeriodEnd);
                UnitOfWork.GetRepository<DocumentVotingLink>().Save(votingLink);
            }
        }

        /// <summary>
        /// Moves the document to Section B at the passed meeting.
        /// </summary>
        /// <param name="meeting">The meeting the movement should occur against.</param>
        private void MoveToSectionB(Meeting meeting)
        {
            var sectionB = UnitOfWork.GetRepository<Section>().GetSection(SectionCode.B);
            m_changeProposal.Movements.Add(new Movement(m_changeProposal, sectionB, meeting));

            UnitOfWork.GetRepository<ChangeProposal>().Save(m_changeProposal);
        }
    }
}
