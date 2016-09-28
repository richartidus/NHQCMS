using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
{
    /// <summary>
    /// Tests for the <see cref="VotingPeriodService"/> class.
    /// </summary>
    [TestClass]
    public class VeriodPeriodServiceTests
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private Mock<UnitOfWork> _unitOfWork;

        /// <summary>
        /// Sets up the test enviornment.
        /// </summary>
        [TestInitialize]
        public void TestIntiailize()
        {
            _unitOfWork = new Mock<UnitOfWork>();
        }


        [TestMethod]
        public void GetActiveVotingPeriodForGroup_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var votingPeriodService = new VotingPeriodService(_unitOfWork.Object);
                var activeVotingPeriod = votingPeriodService.GetActiveVotingPeriodForGroup(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("group", exception.ParamName);
            }
        }
    }
}
