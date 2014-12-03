using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Globalization;

namespace Nato.Cms.Models.Domain.Tests
{
    [TestClass]
    public class DocumentVotingLinkTests
    {
        [TestMethod]
        public void NewDocumentVotingLink_Test()
        {
            DocumentVotingLink docVoting = new DocumentVotingLink(1, 1, DateTime.UtcNow.AddDays(10));
            
            Assert.IsTrue(docVoting.VotingStarted.Equals(DateTime.UtcNow));
        }

        [TestMethod]
        public void EndVoting_Test()
        {
            DocumentVotingLink docVoting = new DocumentVotingLink(1, 1, DateTime.UtcNow.AddDays(10));

            docVoting.EndVoting();

            Assert.IsTrue(docVoting.VotingEnded.Equals(DateTime.UtcNow));
        }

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
