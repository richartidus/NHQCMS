using Moq;

namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Mock NATO ranks & titles for use in tests.
    /// </summary>
    static class NatoRankTitleModels
    {
        /// <summary>
        /// Gets a mock Mr. title.
        /// </summary>
        /// <returns>Mocked Mr. NatoRankTitle.</returns>
        public static NatoRankTitle GetMr()
        {
            var mockNatoRankTitle = new Mock<NatoRankTitle>("Mr", 1);
            mockNatoRankTitle.Object.RankOrTitle = NatoRankTitle.RankTitle.Title;

            return mockNatoRankTitle.Object;
        }
    }
}
