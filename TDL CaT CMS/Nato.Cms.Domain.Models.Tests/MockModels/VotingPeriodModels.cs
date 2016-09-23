using System;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Sample <see cref="VotingPeriod"/> models for use in tests.
    /// </summary>
    public static class VotingPeriodModels
    {
        /// <summary>
        /// Gets an <see cref="VotingPeriod"/> which is considered to be valid in tests.
        /// </summary>
        /// <param name="id">ID for the sample object.</param>
        /// <returns>Object that is considered valid in tests.</returns>
        public static VotingPeriod GetValidVotingPeriod()
        {
            return new VotingPeriod(
                new DateTime(2010, 6, 1),
                new DateTime(2010, 6, 15),
                new DateTime(2010, 6, 8),
                GroupModels.GetValidCapabilityTeam().Id);
        }
    }
}
