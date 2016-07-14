namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Sample <see cref="DocumentType"/> models for use in tests.
    /// </summary>
    public static class DocumentTypeModels
    {
        /// <summary>
        /// Gets an <see cref="ImsDocumentType"/> which is considered to be valid in tests.
        /// </summary>
        /// <returns>Document type that is considered valid in tests.</returns>
        public static ImsDocumentType GetValidImsDocumentType()
        {
            return new ImsDocumentType("MCM");
        }

        /// <summary>
        /// Gets a <see cref="PaperDocumentType"/> for a Working Paper.
        /// </summary>
        /// <returns>Valid document type.</returns>
        public static PaperDocumentType GetValidWorkingPaperDocumentType()
        {
            return new PaperDocumentType("Working Paper", false);
        }

        /// <summary>
        /// Gets a <see cref="PaperDocumentType"/> for a Information Paper.
        /// </summary>
        /// <returns>Valid document type.</returns>
        public static PaperDocumentType GetValidInformationPaperDocumentType()
        {
            return new PaperDocumentType("Information Paper", false);
        }
    }
}
