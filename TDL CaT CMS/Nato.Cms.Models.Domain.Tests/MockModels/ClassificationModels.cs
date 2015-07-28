namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Gets mocked Classifications for use in tests.
    /// </summary>
    static class ClassificationModels
    {
        /// <summary>
        /// Gets a mocked NATO Unclassified classification.
        /// </summary>
        /// <returns>Mock NATO Unclassified classification.</returns>
        public static Classification GetNatoUnclassified()
        {
            var mockClassification = MockModelHelpers.GetStrictMockRepository().Create<Classification>(
                "NATO Unclassified", true, 1);
            return mockClassification.Object;
        }
    }
}
