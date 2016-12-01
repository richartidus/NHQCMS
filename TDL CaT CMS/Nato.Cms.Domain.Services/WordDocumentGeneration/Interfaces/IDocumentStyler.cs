using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.Interfaces
{
    /// <summary>
    /// Defines all the <see cref="Style"/>s for the document.
    /// </summary>
    public interface IDocumentStyler
    {
        /// <summary>
        /// Appends the <see cref="Style"/>s to the document.
        /// </summary>
        /// <param name="document">The document to append <see cref="Style"/>s to.</param>
        /// <param name="defaultFont">The default font.</param>
        /// <param name="defaultFontSize">The default font size.</param>
        void AppendStylesToDocument(WordprocessingDocumentFacade document, string defaultFont = "Arial", string defaultFontSize = "24");
    }
}
