using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Voting;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using CmsUser = Nato.Cms.Domain.Models.User;

namespace Nato.Cms.Domain.Workflows.Documents
{
    /// <summary>
    /// Work flow used by change proposal documents.
    /// </summary>
    internal class ChangeProposalWorkflow : BaseDocumentWorkflow
    {
        /// <summary>
        /// The change proposal the work flow is for.
        /// </summary>
        private readonly ChangeProposal _changeProposal;

        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposalWorkflow"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for database access.</param>
        /// <param name="changeProposal">The document the work flow is operating on.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        public ChangeProposalWorkflow(
            UnitOfWork unitOfWork,
            ChangeProposal changeProposal,
            IDocumentRevisionService documentRevisionService)
            : base(unitOfWork, changeProposal, documentRevisionService)
        {
            _changeProposal = changeProposal;
        }

        /// <summary>
        /// Publishes the Change Proposal and moves it to section B if it is revision 0.
        /// </summary>
        /// <param name="userPerformingAction">The <see cref="CmsUser"/> performing the action.</param>
        /// <returns>The publish Change Proposal.</returns>
        public override Revision Publish(CmsUser userPerformingAction)
        {
            var publishedRevision = base.Publish(userPerformingAction);

            if (publishedRevision.IsInitialRevision)
            {
                MoveToSectionB(publishedRevision.Meeting);
            }

            EndExistingVotingLinksForDocument(publishedRevision.Document);

            AddDocumentToVotingPeriod(publishedRevision);

            return publishedRevision;
        }

        /// <summary>
        /// If the revision was approved before the Voting Association Date then add the Revision to
        /// the Active Voting Period for the Meeting <see cref="getVotingPeriod()"/>.
        /// </summary>
        /// <param name="publishedRevision">The Revision to add or not add to a Meeting's Voting Period.</param>
        private void AddDocumentToVotingPeriod(Revision publishedRevision)
        {
            if (publishedRevision.ApprovedDate <= GetVotingPeriod(publishedRevision).VotingAssociationDate)
            {
                AddToActiveVotingPeriod(publishedRevision);
            }
        }

        /// <summary>
        /// Given a published Revision, return the Voting Period for the Meeting that it was submitted to.
        /// </summary>
        /// <param name="publishedRevision">
        /// The current meeting that is open is the Meeting that the revision is published at.
        /// A Meeting has a Voting Period which contains the Voting Association Date.
        /// This is used to determine whether the published Revision should be added to the
        /// Meeting's Active Voting Period.
        /// </param>
        /// <returns>The whole voting period object.</returns>
        private VotingPeriod GetVotingPeriod(Revision publishedRevision)
        {
            return UnitOfWork.GetRepository<VotingPeriod>()
                .Get(vp => vp.Meeting.Id == publishedRevision.Meeting.Id)
                .FirstOrDefault();
        }

        /// <summary>
        /// Ends any existing voting periods for a document.
        /// </summary>
        /// <param name="document">The document to end existing voting periods for.</param>
        private void EndExistingVotingLinksForDocument(Document document)
        {
            var existingVotingLinks = UnitOfWork.GetRepository<RevisionVotingPeriodLink>().Get(
                votingLink =>
                    votingLink.Revision.Document.Id == document.Id
                    && votingLink.End > DateTime.Now);
            foreach (var existingLink in existingVotingLinks)
            {
                existingLink.EndVoting();
            }
        }

        /// <summary>
        /// Adds the passed revision to the active voting period.
        /// </summary>
        /// <param name="publishedRevision">The revision to add to an active voting period.</param>
        private void AddToActiveVotingPeriod(Revision publishedRevision)
        {
            var activeVotingPeriod = UnitOfWork.GetRepository<VotingPeriod>().Get(
                period =>
                    period.Meeting.Id == publishedRevision.Meeting.Id
                    && period.Active)
                .FirstOrDefault();
            if (activeVotingPeriod != null)
            {
                var votingLink = new RevisionVotingPeriodLink(
                    publishedRevision,
                    activeVotingPeriod,
                    true);
                UnitOfWork.GetRepository<RevisionVotingPeriodLink>().Save(votingLink);
            }
        }

        /// <summary>
        /// Moves the document to Section B at the passed meeting.
        /// </summary>
        /// <param name="meeting">The meeting the movement should occur against.</param>
        private void MoveToSectionB(Meeting meeting)
        {
            var sectionB = UnitOfWork.GetRepository<Section>().GetSection(SectionCode.B);
            _changeProposal.Movements.Add(new Movement(_changeProposal, sectionB, meeting));

            UnitOfWork.GetRepository<ChangeProposal>().Save(_changeProposal);
        }
    }
}
