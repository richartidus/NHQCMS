using System;
using System.Text.RegularExpressions;
using Nato.Cms.Models.Domain.Validators;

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

                var abbreviationValidator = new AbbreviationValidator(
                    m_Abbreviation_Max_Length,
                    m_AbbreviationLengthType,
                    m_AbbreviationValidRegex);
                if (!abbreviationValidator.AbbreviationValid(value))
                {
                    throw new ArgumentException("Abbreviation");
                }

                m_Abbreviation = value;
            }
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
