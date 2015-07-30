using System.Collections.Generic;
using Moq;

namespace Nato.Cms.Models.Domain.Tests.MockModels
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
            var mockReleasabilities = new List<Releasability>
            {
                ReleasabilityModels.GetValidReleasability()
            };

            var mockNation = new Mock<Nation>();
            mockNation.SetupGet(nation => nation.Releasabilities).Returns(mockReleasabilities);

            return mockNation.Object;
        }
    }
}
