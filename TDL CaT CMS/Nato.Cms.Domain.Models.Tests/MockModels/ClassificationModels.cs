namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mocked classification models for using in tests.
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
            return new Classification("Example Classification", id);
        }

        /// <summary>
        /// Gets the 'Public' <see cref="Classification"/>.
        /// </summary>
        /// <param name="id">The Id of the <see cref="Classification"/> to set.</param>
        /// <returns>The 'Public' <see cref="Classification"/>.</returns>
        public static Classification GetPublicClassification(int id = 0)
        {
            return new Classification(Classification.PublicName, id);
        }
    }
}
