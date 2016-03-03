using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests.Helpers
{
    [TestClass]
    public class ReleasabilityMembersHelperTests
    {
        [TestMethod]
        public void PopulateCommunityNations_ForNationList_ReturnsCorrectNationList()
        {
            var releasabilityMembersViewModel = new ReleasabilityMembersHelper(
                    GetMockCommunity().Object,
                    GetMockNation().Object);

        }

        /// <summary>
        /// Mocks the Get() call of the Community Repository.
        /// </summary>
        /// <returns>A Mocked Generic Repository of the Communtiy.</returns>
        private Mock<GenericRepository<Community>> GetMockCommunity()
        {
            var communities = new List<Community>
            {
                new Community("Test Communtiy 1", "ABC", 1),
                new Community("Test Communtiy 2", "DEF", 2)
            };

            var mockCommunity = new Mock<GenericRepository<Community>>();
            mockCommunity.Setup(community => community.Get(It.IsAny<bool>()))
                .Returns(communities);

            return mockCommunity;
        }

        /// <summary>
        /// Mocks the Get() call of the Nation Repository.
        /// </summary>
        /// <returns>A Mocked Generic Repository of Nation.</returns>
        private Mock<GenericRepository<Nation>> GetMockNation()
        {
            var nations = new List<Nation>
            {
                new Nation("Test Nation 1", 1),
                new Nation("Test Nation 2", 2)
            };

            var mockNation = new Mock<GenericRepository<Nation>>();
            mockNation.Setup(nation => nation.Get(It.IsAny<bool>()))
                .Returns(nations);

            return mockNation;
        }
    }
}
