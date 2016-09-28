using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Voting;
using Nato.Cms.Domain.Services.EntityServices.Voting;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.EntityServices.Voting
{
    /// <summary>
    /// Unit tests for <see cref="RevisionVotingPeriodLinkService"/>.
    /// </summary>
    [TestClass]
    public class RevisionVotingPeriodLinkServiceTests
    {
        /// <summary>
        /// Ensures that the validation in <see cref="RevisionVotingPeriodLinkService"/> throws if
        /// <see cref="RevisionVotingPeriodLink.End"/> is before <see cref="RevisionVotingPeriodLink.Start"/>.
        /// </summary>
        [TestMethod]
        public void Save_EndBeforeStart_Throws()
        {
            var service = GetServiceWithMocks();

            // Create the entity and set its end date to before the start date.
            var invalidRevisionVotingPeriodLink = new RevisionVotingPeriodLink(
                RevisionModels.GetValidRevision(),
                VotingPeriodModels.GetValidVotingPeriod());
            invalidRevisionVotingPeriodLink.End = invalidRevisionVotingPeriodLink.Start.AddDays(-1);

            try
            {
                service.Save(invalidRevisionVotingPeriodLink);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                CollectionAssert.Contains(exception.ModelErrors.Keys, nameof(RevisionVotingPeriodLink.End));
            }
        }

        /// <summary>
        /// Ensures that the validation in <see cref="RevisionVotingPeriodLinkService"/> throws if
        /// <see cref="RevisionVotingPeriodLink.End"/> is after the associated <see cref="VotingPeriod.PeriodEnd"/>
        /// date.
        /// </summary>
        [TestMethod]
        public void Save_EndAfterVotingPeriodEnd_Throws()
        {
            var service = GetServiceWithMocks();

            // Create the entity and set its end date to after the voting period's end date.
            var invalidRevisionVotingPeriodLink = new RevisionVotingPeriodLink(
                RevisionModels.GetValidRevision(),
                VotingPeriodModels.GetValidVotingPeriod());
            invalidRevisionVotingPeriodLink.End = invalidRevisionVotingPeriodLink.VotingPeriod.PeriodEnd.AddDays(1);

            try
            {
                service.Save(invalidRevisionVotingPeriodLink);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                CollectionAssert.Contains(exception.ModelErrors.Keys, nameof(RevisionVotingPeriodLink.End));
            }
        }

        /// <summary>
        /// Creates a <see cref="RevisionVotingPeriodLinkService"/> using a mock unit of work.
        /// </summary>
        /// <returns>Created service using mocks.</returns>
        private static RevisionVotingPeriodLinkService GetServiceWithMocks()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockRevisionVotingPeriodLinkSetup().Object);

            return new RevisionVotingPeriodLinkService(mockUnitOfWork.Object);
        }
    }
}
