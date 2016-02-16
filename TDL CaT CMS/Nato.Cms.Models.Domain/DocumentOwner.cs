using System;
using System.Text.RegularExpressions;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Document owners are a <see cref="NatoWorkingStructureEntity"/>" who can produce documents within the CMS
    /// </summary>
    public abstract class DocumentOwner : NatoWorkingStructureEntity
    {
        /// <summary>
        /// Maximum length of standard abbreviation
        /// </summary>
        private readonly ushort m_Abbreviation_Max_Length;

        /// <summary>
        /// The type of abbreviation length.
        /// </summary>
        private readonly AbbreviationLengthType m_AbbreviationLengthType;

        /// <summary>
        /// The regex to check for a valid abbreviation.
        /// </summary>
        private readonly string m_AbbreviationValidRegex;

        /// <summary>
        /// Member variable for <see cref="Abbreviation"/> property
        /// </summary>
        private string m_Abbreviation = string.Empty;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Name of the document owner</param>
        /// <param name="abbreviationLength">Length of abbreviation</param>
        /// <param name="abbreviationLengthType">Whether lenghth of abbreviation is max value or require number</param>
        /// <param name="abbreviationValidRegex">Regex for validating abbreviation of document owner</param>
        /// <param name="nameValidRegex">Regex for validating name of document owner</param>
        /// <param name="id">Database id of the document owner</param>
        protected DocumentOwner(
            string name,
            ushort abbreviationLength,
            AbbreviationLengthType abbreviationLengthType,
            string abbreviationValidRegex,
            string nameValidRegex,
            int id)
            : base(name, nameValidRegex, id)
        {
            m_Abbreviation_Max_Length = abbreviationLength;
            m_AbbreviationLengthType = abbreviationLengthType;
            m_AbbreviationValidRegex = abbreviationValidRegex;
        }

        /// <summary>
        /// Abbreviation of the nation
        /// </summary>
        public string Abbreviation
        {
            get
            {
                return m_Abbreviation;
            }

            set
            {
                value = value.Trim();

                if (
                    !AbbreviationValid(
                        value,
                        m_Abbreviation_Max_Length,
                        m_AbbreviationLengthType,
                        m_AbbreviationValidRegex))
                {
                    throw new ArgumentException("Abbreviation");
                }

                m_Abbreviation = value;
            }
        }

        /// <summary>
        /// Validate abbreviation
        /// </summary>
        /// <param name="abbreviation">Abbreviation to validate</param>
        /// <param name="length">Length abbreviation must be</param>
        /// <returns>Result of check</returns>
        protected bool AbbreviationValid(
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
        private bool AbbreviationLengthValid(string abbreviation, ushort length, AbbreviationLengthType lengthType)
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
        private bool AbbreviationCharactersValid(string abbreviation, string abbreviationRegex)
        {
            var regEx = new Regex(abbreviationRegex);
            return regEx.IsMatch(abbreviation);
        }
    }

    /// <summary>
    /// Type of abbreviation length.
    /// </summary>
    public enum AbbreviationLengthType
    {
        /// <summary>
        /// Forces length to be equal to the max abbreviation length.
        /// </summary>
        Required = 0,

        /// <summary>
        /// Allows length to be shorted than the max abbreviation length.
        /// </summary>
        Max = 1
    }
}
