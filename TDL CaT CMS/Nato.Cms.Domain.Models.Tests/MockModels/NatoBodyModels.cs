using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mock body models for use in tests.
    /// </summary>
    public static class NatoBodyModels
    {
        /// <summary>
        /// Gets a NATO body which is considered to be valid in tests.
        /// </summary>
        /// <param name="id">ID for the valid body.</param>
        /// <returns>Body that is considered valid in tests.</returns>
        public static NatoBody GetValidNatoBody(int id = 1)
        {
            return new NatoBody("Allied Command Operations", id)
            {
                Abbreviation = "ACO"
            };
        }
    }
}
