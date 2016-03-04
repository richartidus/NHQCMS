using System.Text.RegularExpressions;

namespace Nato.Cms.Models.Domain.Constraints
{
    /// <summary>
    /// Validates abbreviations to ensure they are valid.
    /// </summary>
    internal static class AbbreviationValidator
    {
        /// <summary>
        /// Validates an abbreviation.
        /// </summary>
        /// <param name="abbreviation">Abbreviation to validate.</param>
        /// <param name="length">Length of the abbreviation.</param>
        /// <param name="lengthType">Whether the length must be matched exactly, or if it is a maximum limit.</param>
        /// <param name="abbreviationRegex">Regex that the abbreviation must match.</param>
        /// <returns>Result of validation.</returns>
        public static bool AbbreviationValid(
            string abbreviation,
            ushort length,
            AbbreviationLengthType lengthType,
            string abbreviationRegex)
        {
            return AbbreviationCharactersValid(abbreviation, abbreviationRegex)
                   && AbbreviationLengthValid(abbreviation, length, lengthType);
        }

        /// <summary>
        /// Checks the length of an abbreviation.
        /// </summary>
        /// <param name="abbreviation">The abbreviation to check.</param>
        /// <param name="length">The maximum length of the abbreviation.</param>
        /// <param name="lengthType">Whether the abbreviation must be == or <= the passed max length.</param>
        /// <returns>True on valid length. False on invalid.</returns>
        private static bool AbbreviationLengthValid(string abbreviation, ushort length, AbbreviationLengthType lengthType)
        {
            if (lengthType == AbbreviationLengthType.Required)
            {
                return abbreviation.Length == length;
            }
            else
            {
                return abbreviation.Length <= length;
            }
        }

        /// <summary>
        /// Checks that abbreviation doesn't contain invalid characters
        /// </summary>
        /// <param name="abbreviation">Abbreviation to check</param>
        /// <returns>Result of character check</returns>
        private static bool AbbreviationCharactersValid(string abbreviation, string abbreviationRegex)
        {
            var regEx = new Regex(abbreviationRegex);
            return regEx.IsMatch(abbreviation);
        }
    }
}
