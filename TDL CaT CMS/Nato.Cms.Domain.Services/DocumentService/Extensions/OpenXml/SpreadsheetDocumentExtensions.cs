using System;
using System.Linq;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Nato.Cms.Domain.Services.DocumentService.Extensions.OpenXml
{
    /// <summary>
    /// Extension methods for <see cref="SpreadsheetDocument"/> and child elements.
    /// </summary>
    internal static class SpreadsheetDocumentExtensions
    {
        /// <summary>
        /// Replaces all instances of a string in a string table.
        /// </summary>
        /// <param name="stringTable">The string table to replace the string in.</param>
        /// <param name="oldValue">The old string value.</param>
        /// <param name="newValue">The new string value.</param>
        public static void ReplaceString(
            this SharedStringTable stringTable,
            string oldValue,
            string newValue)
        {
            var matchingTexts = stringTable
                .Descendants<Text>()
                .Where(text => text.Text == oldValue)
                .ToList();

            if (!matchingTexts.Any())
            {
                throw new InvalidOperationException(string.Format("Could not find {0} in string table.", oldValue));
            }

            foreach (var matchingText in matchingTexts)
            {
                matchingText.Text = newValue;
            }
        }
    }
}
