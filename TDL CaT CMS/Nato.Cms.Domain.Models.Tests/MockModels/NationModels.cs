using System.Collections.Generic;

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
        /// <returns>Valid nation.</returns>
        public static Nation GetValidNation()
        {
            var nation = new Nation("United Kingdom", 1);
            nation.Communities = new List<Community>
            {
                CommunityModels.GetValidCommunity()
            };
            return nation;
        }
    }
}
