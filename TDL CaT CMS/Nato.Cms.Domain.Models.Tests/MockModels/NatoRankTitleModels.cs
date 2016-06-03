using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Tests.MockModels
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
            return new NatoRankTitle("Mr", RankTitle.Title, 1);
        }

        /// <summary>
        /// Gets an <see cref="NatoRankTitle"/> which is a rank considered to be valid in tests.
        /// </summary>
        /// <returns>Object that is considered valid in tests.</returns>
        public static NatoRankTitle GetValidRank()
        {
            return new NatoRankTitle("Cdr", RankTitle.Rank, 2);
        }

        /// <summary>
        /// Gets an <see cref="NatoRankTitle"/> which is a NATO grade (civilian) considered to be valid in tests.
        /// </summary>
        /// <returns>Object that is considered valid in tests.</returns>
        public static NatoRankTitle GetValidNatoGradeCivilian()
        {
            return new NatoRankTitle("A1", RankTitle.NatoGradeCivilian, 3);
        }
    }
}
