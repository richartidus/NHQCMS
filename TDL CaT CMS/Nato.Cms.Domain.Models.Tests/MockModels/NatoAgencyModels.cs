using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mock agency models for use in tests.
    /// </summary>
    public static class NatoAgencyModels
    {
        /// <summary>
        /// Gets a NATO agency which is considered to be valid in tests.
        /// </summary>
        /// <param name="id">ID for the valid agency.</param>
        /// <returns>Agency that is considered valid in tests.</returns>
        public static NatoAgency GetValidNatoAgency(int id = 1)
        {
            return new NatoAgency("International Military Staff", NatoBodyModels.GetValidNatoBody(), id);
        }
    }
}
