namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Mock agency models for use in tests.
    /// </summary>
    public static class NatoAgencyModels
    {
        /// <summary>
        /// Gets a NATO agency which is considered to be valid in tests.
        /// </summary>
        /// <returns>Agency that is considered valid in tests.</returns>
        public static NatoAgency GetValidNatoAgency()
        {
            return new NatoAgency("International Military Staff", NatoBodyModels.GetValidNatoBody(), 1);
        }
    }
}
