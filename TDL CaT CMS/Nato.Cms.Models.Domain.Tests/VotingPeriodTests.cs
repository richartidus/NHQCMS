using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Globalization;

namespace Nato.Cms.Models.Domain.Tests
{
    [TestClass]
    public class VotingPeriodTests
    {
        [TestMethod]
        public void NewVotingPeriod_Test()
        {
            DateTime startDate = DateTime.UtcNow;
            DateTime finishTime = DateTime.UtcNow.AddMonths(1);

            VotingPeriod votePeriod = new VotingPeriod(startDate, finishTime, 1,1);

            Assert.IsTrue(votePeriod.PeriodStart.Equals(startDate));
        }

        [TestMethod]
        public void ChangePeriodStart_Test()
        {
            DateTime startDate = DateTime.ParseExact("03.01.1995","dd.mm.yyyy",CultureInfo.InvariantCulture);
            DateTime finishTime = DateTime.UtcNow.AddMonths(1);

            VotingPeriod votePeriod = new VotingPeriod(startDate, finishTime, 1,1);

            votePeriod.ChangePeriodStart(DateTime.UtcNow);
        }

        [TestMethod]
        public void ChangePeriodEndTest()
        {
            DateTime startDate = DateTime.ParseExact("03.01.1995", "dd.mm.yyyy", CultureInfo.InvariantCulture);
            DateTime finishTime = DateTime.UtcNow.AddMonths(1);

            DateTime newFinish = DateTime.UtcNow.AddYears(1);

            VotingPeriod votePeriod = new VotingPeriod(startDate, finishTime, 1, 1);

            votePeriod.ChangePeriodEnd(newFinish);

            Assert.IsTrue(votePeriod.PeriodEnd.Equals(newFinish));
        }

        [TestMethod]
        public void CloseVotingPeriod()
        {
            DateTime startDate = DateTime.UtcNow;
            DateTime finishTime = DateTime.UtcNow.AddMonths(1);

            VotingPeriod votePeriod = new VotingPeriod(startDate, finishTime, 1,1);

            votePeriod.CloseVotingPeriod();

            Assert.IsTrue(votePeriod.PeriodEnd.Equals(DateTime.UtcNow));
        }

        [TestMethod]
        public void OpenPeriodTest()
        {
            DateTime startDate = DateTime.UtcNow;
            DateTime finishTime = DateTime.UtcNow.AddMonths(1);

            VotingPeriod votePeriod = new VotingPeriod(startDate, finishTime, 1, 1);

            votePeriod.ActivatePeriod();

            Assert.IsTrue(votePeriod.Active);
        }


        [TestMethod]
        public void NewVotingHistoryTest()
        {
            VotingHistory voteHistory = new VotingHistory(1,1,1,1);

            Assert.IsTrue(voteHistory.VoteDate.Equals(DateTime.UtcNow));
            Assert.IsTrue(voteHistory.NationId.Equals(1));
        }
    }
}
