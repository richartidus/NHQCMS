using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Domain.Models.Tests
{
    [TestClass]
    public class DocumentVotingLinkTests
    {
        [TestMethod]
        public void ChangeVotingStart_Test()
        {
            DocumentVotingLink docVoting = new DocumentVotingLink(1, 1, DateTime.UtcNow.AddDays(10));

            DateTime newDate = DateTime.UtcNow.AddDays(3);

            docVoting.ChangeVotingStart(newDate);

            Assert.IsTrue(docVoting.VotingStarted.Equals(newDate));
        }
    }
}
