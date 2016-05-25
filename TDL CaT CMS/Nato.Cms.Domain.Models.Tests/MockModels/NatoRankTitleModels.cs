using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Sample <see cref="NatoRankTitle"/> models for use in tests.
    /// </summary>
    public static class NatoRankTitleModels
    {
        /// <summary>
        /// Gets an <see cref="NatoRankTitle"/> which is a title considered to be valid in tests.
        /// </summary>
        /// <returns>Object that is considered valid in tests.</returns>
        public static NatoRankTitle GetValidTitle()
        {
            return new NatoRankTitle("Mr", 1)
            {
                RankOrTitle = RankTitle.Title
            };
        }

        /// <summary>
        /// Gets an <see cref="NatoRankTitle"/> which is a rank considered to be valid in tests.
        /// </summary>
        /// <returns>Object that is considered valid in tests.</returns>
        public static NatoRankTitle GetValidRank()
        {
            return new NatoRankTitle("Cdr", 2)
            {
                RankOrTitle = RankTitle.Rank
            };
        }
    }
}
