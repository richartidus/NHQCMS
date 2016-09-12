using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Voting;

namespace Nato.Cms.Domain.Models.Tests.Voting
{
    /// <summary>
    /// Unit tests for <see cref="RevisionVotingPeriodLink"/>.
    /// </summary>
    [TestClass]
    public class RevisionVotingPeriodLinkTests
    {
        /// <summary>
        /// Ensures that the constructor of <see cref="RevisionVotingPeriodLink"/> throws if a null
        /// <see cref="Revision"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullRevision_Throws()
        {
            try
            {
                new RevisionVotingPeriodLink(null, VotingPeriodModels.GetValidVotingPeriod());
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("revision", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that the constructor of <see cref="RevisionVotingPeriodLink"/> throws if a null
        /// <see cref="VotingPeriod"/> is provided.
        /// </summary>
        [TestMethod]
        public void Constructor_NullVotingPeriod_Throws()
        {
            try
            {
                new RevisionVotingPeriodLink(RevisionModels.GetValidRevision(), null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("votingPeriod", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that the constructor of <see cref="RevisionVotingPeriodLink"/> correctly sets
        /// <see cref="RevisionVotingPeriodLink.Revision"/>.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsRevision()
        {
            var expectedRevision = RevisionModels.GetValidRevision();

            var revisionVotingPeriodLink = new RevisionVotingPeriodLink(
                expectedRevision,
                VotingPeriodModels.GetValidVotingPeriod());

            Assert.AreEqual(expectedRevision, revisionVotingPeriodLink.Revision);
        }

        /// <summary>
        /// Ensures that the constructor of <see cref="RevisionVotingPeriodLink"/> correctly sets
        /// <see cref="RevisionVotingPeriodLink.VotingPeriod"/>.
        /// </summary>
        [TestMethod]
        public void Constructor_Valid_SetsVotingPeriod()
        {
            var expectedVotingPeriod = VotingPeriodModels.GetValidVotingPeriod();

            var revisionVotingPeriodLink = new RevisionVotingPeriodLink(
                RevisionModels.GetValidRevision(),
                expectedVotingPeriod);

            Assert.AreEqual(expectedVotingPeriod, revisionVotingPeriodLink.VotingPeriod);
        }

        /// <summary>
        /// Ensures that the constructor of <see cref="RevisionVotingPeriodLink"/> correctly sets
        /// <see cref="RevisionVotingPeriodLink.Start"/> to <see cref="VotingPeriod.PeriodStart"/> when the StartNow
        /// variable is false.
        /// </summary>
        [TestMethod]
        public void Constructor_StartNowFalse_SetsStartToVotingPeriodStart()
        {
            var expectedVotingPeriod = VotingPeriodModels.GetValidVotingPeriod();

            var revisionVotingPeriodLink = new RevisionVotingPeriodLink(
                RevisionModels.GetValidRevision(),
                expectedVotingPeriod,
                false);

            Assert.AreEqual(expectedVotingPeriod.PeriodStart, revisionVotingPeriodLink.Start);
        }
    }
}
