using System.Collections.Generic;

namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Mocked nation models for using in tests.
    /// </summary>
    static class NationModels
    {
        /// <summary>
        /// Gets a collection of all mocked nations.
        /// </summary>
        /// <returns>Collection of mocked nations.</returns>
        public static ICollection<Nation> GetAllNations()
        {
            var mockNations = new List<Nation>
            {
                GetUnitedKingdom()
            };

            return mockNations;
        } 

        /// <summary>
        /// Mocked nation for the United Kingdom.
        /// </summary>
        /// <returns>United Kingdom nation for use in tests.</returns>
        public static Nation GetUnitedKingdom()
        {
            var mockNation = MockModelHelpers.GetStrictMockRepository().Create<Nation>(
                "United Kingdom", 28);
            mockNation.Object.ShortAbbreviation = "UK";
            mockNation.SetupGet(nation => nation.Community).Returns(CommunityModels.GetNato);

            return mockNation.Object;
        }
    }
}
