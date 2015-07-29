using Moq;

namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Mock releasabilities for use in tests.
    /// </summary>
    public static class ReleasabilityModels
    {
        /// <summary>
        /// Gets a mock EAPC/Australia releasability.
        /// </summary>
        /// <returns>Mocked EAPC/Australia releasability.</returns>
        public static Releasability GetEapcAndAustraliaReleasability()
        {
            var mockReleasability = new Mock<Releasability>(
                "EAPC and Australia", 1);
            return mockReleasability.Object;
        }
    }
}
