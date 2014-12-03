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
        public void CloseVotingPeriod()
        {
            DateTime startDate = DateTime.UtcNow;
            DateTime finishTime = DateTime.UtcNow.AddMonths(1);

            VotingPeriod votePeriod = new VotingPeriod(startDate, finishTime, 1,1);

            votePeriod.CloseVotingPeriod();

            Assert.IsTrue(votePeriod.PeriodEnd.Equals(DateTime.UtcNow));
        }
    }
}
