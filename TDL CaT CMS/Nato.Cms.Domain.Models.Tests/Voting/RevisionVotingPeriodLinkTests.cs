using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Exceptions;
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

        /// <summary>
        /// Ensures that <see cref="RevisionVotingPeriodLink.End"/> throws if set to a value which is earlier than
        /// <see cref="RevisionVotingPeriodLink.Start"/>.
        /// </summary>
        [TestMethod]
        public void End_BeforeStart_Throws()
        {
            var revisionVotingPeriodLink = new RevisionVotingPeriodLink(
                RevisionModels.GetValidRevision(),
                VotingPeriodModels.GetValidVotingPeriod());
            var dateBeforeStart = revisionVotingPeriodLink.Start.AddDays(-1);

            try
            {
                revisionVotingPeriodLink.End = dateBeforeStart;
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                CollectionAssert.Contains(exception.ModelErrors.Keys, nameof(RevisionVotingPeriodLink.End));
            }
        }

        /// <summary>
        /// Ensures that <see cref="RevisionVotingPeriodLink.End"/> throws if set to a value which is after the
        /// associated <see cref="VotingPeriod.PeriodEnd"/> date.
        /// </summary>
        [TestMethod]
        public void End_AfterVotingPeriodEnd_Throws()
        {
            var revisionVotingPeriodLink = new RevisionVotingPeriodLink(
                RevisionModels.GetValidRevision(),
                VotingPeriodModels.GetValidVotingPeriod());
            var dateAfterVotingPeriod = revisionVotingPeriodLink.VotingPeriod.PeriodEnd.AddDays(1);

            try
            {
                revisionVotingPeriodLink.End = dateAfterVotingPeriod;
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                CollectionAssert.Contains(exception.ModelErrors.Keys, nameof(RevisionVotingPeriodLink.End));
            }
        }
    }
}
