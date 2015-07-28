namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Mock releasabilities for use in tests.
    /// </summary>
    static class ReleasabilityModels
    {
        /// <summary>
        /// Gets a mock EAPC/Australia releasability.
        /// </summary>
        /// <returns>Mocked EAPC/Australia releasability.</returns>
        public static Releasability GetEapcAndAustraliaReleasability()
        {
            var mockReleasability = MockModelHelpers.GetStrictMockRepository().Create<Releasability>(
                "EAPC and Australia", 1);
            return mockReleasability.Object;
        }
    }
}
