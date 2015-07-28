namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Gets mocked community models for use in tests.
    /// </summary>
    static class CommunityModels
    {
        /// <summary>
        /// Gets a mocked community for NATO.
        /// </summary>
        /// <returns>A mocked NATO community.</returns>
        public static Community GetNato()
        {
            var mockCommunity = MockModelHelpers.GetStrictMockRepository().Create<Community>(
                "North Atlantic Treaty Organisation (NATO)", 1);
            mockCommunity.SetupGet(community => community.Nations).Returns(NationModels.GetAllNations);

            return mockCommunity.Object;
        }
    }
}
