namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Sample <see cref="NatoRankTitle"/> models for use in tests.
    /// </summary>
    public static class NatoRankTitleModels
    {
        /// <summary>
        /// Gets an <see cref="NatoRankTitle"/> which is considered to be valid in tests.
        /// </summary>
        /// <returns>Object that is considered valid in tests.</returns>
        public static NatoRankTitle GetValidNatoRankTitle()
        {
            return new NatoRankTitle("Mr", 1);
        }
    }
}
