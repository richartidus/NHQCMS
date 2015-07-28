using Moq;

namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Helpers for creating mocked models.
    /// </summary>
    static class MockModelHelpers
    {
        /// <summary>
        /// Gets a Moq repository that uses the strict MockBehavior.
        /// </summary>
        /// <returns>MockRepository using MockBehavior.Strict.</returns>
        public static MockRepository GetStrictMockRepository()
        {
            return new MockRepository(MockBehavior.Strict);
        }
    }
}
