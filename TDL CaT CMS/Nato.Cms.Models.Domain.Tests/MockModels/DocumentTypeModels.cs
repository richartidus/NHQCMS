namespace Nato.Cms.Models.Domain.Tests.MockModels
{
    /// <summary>
    /// Mock document types for use in tests.
    /// </summary>
    static class DocumentTypeModels
    {
        /// <summary>
        /// Gets a Working Paper document type.
        /// </summary>
        /// <returns>Mock Working Paper document type.</returns>
        public static PaperDocumentType GetWorkingPaper()
        {
            var mockDocumentType = MockModelHelpers.GetStrictMockRepository().Create<PaperDocumentType>(
                "Working Paper", false);
            mockDocumentType.Object.CanCreate = true;

            return mockDocumentType.Object;
        }
    }
}
