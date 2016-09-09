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
    }
}
