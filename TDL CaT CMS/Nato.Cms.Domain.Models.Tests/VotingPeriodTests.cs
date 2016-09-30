using System;
using System.Globalization;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Domain.Models.Tests
{
    /// <summary>
    /// Tests for the <see cref="VotingPeriod"/> class.
    /// </summary>
    [TestClass]
    public class VotingPeriodTests
    {
        /// <summary>
        /// Ensures that the <see cref="VotingPeriod.PeriodStart"/> property is set correctly on construction.
        /// </summary>
        [TestMethod]
        public void NewVotingPeriod_GivenStartDate_AssociatesPeriodStart()
        {
            DateTime startDate = DateTime.UtcNow;
            DateTime finishTime = DateTime.UtcNow.AddMonths(1);

            VotingPeriod votePeriod = new VotingPeriod(startDate, finishTime, 1, 1);

            Assert.IsTrue(votePeriod.PeriodStart.Equals(startDate));
        }

        /// <summary>
        /// Ensures that the <see cref="VotingPeriod.PeriodStart"/> property is set correctly upon calling of the
        /// <see cref="VotingPeriod.ChangePeriodStart(DateTimeOffset)"/> method.
        /// </summary>
        [TestMethod]
        public void ChangePeriodStart_GivenDate_AssociatesPeriodStart()
        {
            DateTime startDate = DateTime.ParseExact("03.01.1995", "dd.mm.yyyy", CultureInfo.InvariantCulture);
            DateTime finishTime = DateTime.UtcNow.AddMonths(1);

            VotingPeriod votePeriod = new VotingPeriod(startDate, finishTime, 1, 1);
            var timeToUpdate = DateTime.UtcNow;

            votePeriod.ChangePeriodStart(timeToUpdate);

            Assert.AreEqual(timeToUpdate, votePeriod.PeriodStart);
        }

        /// <summary>
        /// Ensures that the <see cref="VotingPeriod.PeriodEnd"/> proeprty is set correctly upon calling of the
        /// <see cref="VotingPeriod.ChangePeriodEnd(DateTimeOffset)"/> method.
        /// </summary>
        [TestMethod]
        public void ChangePeriodEnd_GivenDate_AssociatesPeriodEnd()
        {
            DateTime startDate = DateTime.ParseExact("03.01.1995", "dd.mm.yyyy", CultureInfo.InvariantCulture);
            DateTime finishTime = DateTime.UtcNow.AddMonths(1);

            DateTime newFinish = DateTime.UtcNow.AddYears(1);

            VotingPeriod votePeriod = new VotingPeriod(startDate, finishTime, 1, 1);

            votePeriod.ChangePeriodEnd(newFinish);

            Assert.IsTrue(votePeriod.PeriodEnd.Equals(newFinish));
        }

        /// <summary>
        /// Ensures that creating a new <see cref="VotingPeriod"/> sets the <see cref="VotingPeriod.Active"/>
        /// property to true.
        /// </summary>
        [TestMethod]
        public void NewVotingPeriod_GivenNewPeriod_SetsToActive()
        {
            DateTime startDate = DateTime.UtcNow.AddDays(-3);
            DateTime finishTime = DateTime.UtcNow.AddMonths(1);

            VotingPeriod votePeriod = new VotingPeriod(startDate, finishTime, 1, 1);

            Assert.IsTrue(votePeriod.Active);
        }
    }
}
