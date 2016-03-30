namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Sample <see cref="DocumentType"/> models for use in tests.
    /// </summary>
    internal static class DocumentTypeModels
    {
        /// <summary>
        /// Gets an <see cref="ImsDocumentType"/> which is considered to be valid in tests.
        /// </summary>
        /// <returns>Document type that is considered valid in tests.</returns>
        public static ImsDocumentType GetValidImsDocumentType()
        {
            return new ImsDocumentType("MCM");
        }
    }
}
