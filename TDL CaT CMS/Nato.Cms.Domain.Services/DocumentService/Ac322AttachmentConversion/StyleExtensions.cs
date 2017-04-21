using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Domain.Services.DocumentService.Ac322AttachmentConversion
{
    /// <summary>
    /// Extension methods for <see cref="Style"/>.
    /// </summary>
    internal static class StyleExtensions
    {
        /// <summary>
        /// Filters a list of <see cref="Style"/>s to only <see cref="Style"/>s based on a parent.
        /// </summary>
        /// <param name="allStyles">Enumerable to filter.</param>
        /// <param name="parentStyle">Parent to be based on.</param>
        /// <returns>Filtered list of <see cref="Style"/>s.</returns>
        public static IEnumerable<Style> GetBasedOn(this IEnumerable<Style> allStyles, Style parentStyle)
        {
            return allStyles.Where(otherStyle =>
                otherStyle.BasedOn != null
                && otherStyle.BasedOn.Val == parentStyle.StyleId.InnerText);
        }

        /// <summary>
        /// Checks if the style is the default style for <see cref="Paragraph"/>.
        /// </summary>
        /// <param name="style">Style to check.</param>
        /// <returns>True if style is default for paragraphs.</returns>
        /// <remarks>
        /// If true any <see cref="Paragraph"/> without a <see cref="ParagraphStyleId"/> will use this style.
        /// </remarks>
        public static bool IsDefaultParagraphStyle(this Style style)
        {
            return style.Type.Value == StyleValues.Paragraph
                && style.Default != null
                && style.Default == true;
        }
    }
}
