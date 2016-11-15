using Nato.Cms.Domain.Models.DistributionLists;

namespace Nato.Cms.Domain.Models.Tests.MockModels.DistributionLists
{
    /// <summary>
    /// Sample <see cref="DistributionList"/> models for use in tests.
    /// </summary>
    public static class DistributionListModels
    {
        /// <summary>
        /// Gets a <see cref="DistributionList"/> considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the entity.</param>
        /// <returns>Valid entity.</returns>
        public static DistributionList GetValidDistributionList(int id = 0)
        {
            return new DistributionList("Distribution List A", id);
        }
    }
}
