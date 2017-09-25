namespace Nato.Cms.Domain.Services.DocumentService.NumberGeneration
{
    /// <summary>
    /// Interface for document number generators.
    /// </summary>
    public interface IDocumentNumberGenerator
    {
        /// <summary>
        /// Generates the number for a document.
        /// </summary>
        /// <returns>Generated number for the document.</returns>
        string GetNumber();

        /// <summary>
        /// Gets the number for a specific revision of a document.
        /// </summary>
        /// <returns>Generated number for a revision of a document.</returns>
        string GetDocumentNumberForRevision();
    }
}
