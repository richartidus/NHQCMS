namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Mock body models for use in tests.
    /// </summary>
    public static class NatoBodyModels
    {
        /// <summary>
        /// Gets a NATO body which is considered to be valid in tests.
        /// </summary>
        /// <returns>Body that is considered valid in tests.</returns>
        public static NatoBody GetValidNatoBody()
        {
            return new NatoBody("Allied Command Operations", 1)
            {
                Abbreviation = "ACO"
            };
        }
    }
}
