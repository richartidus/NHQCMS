using System;
using System.Text.RegularExpressions;

namespace Nato.Cms.Models.Domain.Validators
{
    /// <summary>
    /// Validates abbreviations to ensure they are valid.
    /// </summary>
    internal class AbbreviationValidator
    {
        private readonly ushort _length;

        private readonly AbbreviationLengthType _lengthType;

        private readonly Regex _abbreviationRegex;

        /// <summary>
        /// Initializes a new instance of the <see cref="AbbreviationValidator"/> class.
        /// </summary>
        /// <param name="length">Allowed length of the abbreviations.</param>
        /// <param name="lengthType">Whether the length must be equal to or less than/equal to.</param>
        /// <param name="abbreviationRegex">Regex that the abbreviation must match.</param>
        public AbbreviationValidator(
            ushort length,
            AbbreviationLengthType lengthType,
            string abbreviationRegex)
        {
            _length = length;
            _lengthType = lengthType;
            _abbreviationRegex = new Regex(abbreviationRegex);
        }

        /// <summary>
        /// Validates an abbreviation.
        /// </summary>
        /// <param name="abbreviation">The abbreviation to check.</param>
        /// <returns>Result of validation.</returns>
        public bool AbbreviationValid(string abbreviation)
        {
            return AbbreviationCharactersValid(abbreviation)
                   && AbbreviationLengthValid(abbreviation);
        }

        /// <summary>
        /// Checks the length of an abbreviation.
        /// </summary>
        /// <param name="abbreviation">The abbreviation to check.</param>
        /// <returns>True on valid length. False on invalid.</returns>
        private bool AbbreviationLengthValid(string abbreviation)
        {
            switch (_lengthType)
            {
                case AbbreviationLengthType.Required:
                    return abbreviation.Length == _length;
                case AbbreviationLengthType.Max:
                    return abbreviation.Length <= _length;
                default:
                    throw new NotImplementedException($"{nameof(AbbreviationLengthType)} not implemented.");
            }
        }

        /// <summary>
        /// Checks that the abbreviation doesn't contain invalid characters.
        /// </summary>
        /// <param name="abbreviation">The abbreviation to check.</param>
        /// <returns>Result of character check.</returns>
        private bool AbbreviationCharactersValid(string abbreviation)
        {
            return _abbreviationRegex.IsMatch(abbreviation);
        }
    }
}
