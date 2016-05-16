namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    ///  Mocked classification models for using in tests.
    /// </summary>
    public static class ClassificationModels
    {
        /// <summary>
        /// Gets a classification considered valid in tests.
        /// </summary>
        /// <param name="id">Unique identifier for the classification.</param>
        /// <returns>Valid classification.</returns>
        public static Classification GetValidClassification(int id = 0)
        {
            var classification = new Classification("Example Classification", true, id);
            return classification;
        }
    }
}
