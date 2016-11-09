using System.Collections.Generic;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mocked nation models for using in tests.
    /// </summary>
    public static class NationModels
    {
        /// <summary>
        /// Gets a nation considered valid in tests.
        /// </summary>
        /// <param name="id">ID for the sample entity.</param>
        /// <returns>Valid nation.</returns>
        public static Nation GetValidNation(int id = 1)
        {
            var nation = new Nation("United Kingdom", id)
            {
                Abbreviation = "GBR",
                Communities = new List<Community>
                {
                    CommunityModels.GetValidCommunity()
                }
            };
            return nation;
        }
    }
}
