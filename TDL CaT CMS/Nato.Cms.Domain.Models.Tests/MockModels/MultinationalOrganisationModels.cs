using System.Collections.Generic;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Sample <see cref="MultinationalOrganisation"/> models for use in tests.
    /// </summary>
    public static class MultinationalOrganisationModels
    {
        /// <summary>
        /// Gets an <see cref="MultinationalOrganisation"/> which is considered to be valid in tests.
        /// </summary>
        /// <param name="id">ID for the sample object.</param>
        /// <returns>Object that is considered valid in tests.</returns>
        public static MultinationalOrganisation GetValidMultinationalOrganisation(int id = 1)
        {
            return new MultinationalOrganisation("Multinational Organisation", "MULTIORG", id);
        }
    }
}
