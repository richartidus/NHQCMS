using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Domain.Services.DocumentService.Ac322AttachmentConversion
{
    /// <summary>
    /// Extension methods for <see cref="Paragraph"/>.
    /// </summary>
    internal static class ParagraphExtensions
    {
        /// <summary>
        /// Gets paragraphs that are not styled and are using the default paragraph style.
        /// </summary>
        /// <param name="paragraphs">Paragraphs to filter.</param>
        /// <returns>Paragraphs that do not have a style assigned.</returns>
        public static IEnumerable<Paragraph> GetUnstyled(this IEnumerable<Paragraph> paragraphs)
        {
            return paragraphs.Where(paragraph =>
                paragraph.ParagraphProperties == null
                || paragraph.ParagraphProperties.ParagraphStyleId == null);
        }
    }
}
