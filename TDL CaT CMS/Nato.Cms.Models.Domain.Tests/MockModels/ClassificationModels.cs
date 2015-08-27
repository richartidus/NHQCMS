namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Sample classifications for use in tests.
    /// </summary>
    public static class ClassificationModels
    {
        /// <summary>
        /// Gets a classification considered to be valid in tests.
        /// </summary>
        /// <returns>Classification named "Valid Classification".</returns>
        public static Classification GetValidClassification()
        {
            const int VALID_CLASSIFICATION_ID = 1;
            var validClassification = new Classification("Valid Classification", true, VALID_CLASSIFICATION_ID);
            return validClassification;
        }
    }
}
