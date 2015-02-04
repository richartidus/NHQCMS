using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Participating Entities are either Nations or agencies that participate in the system
    /// </summary>
    public abstract class ParticipatingEntity : DataStoreEntityBase<ParticipatingEntity, int>
    {
        /// <summary>
        /// Maximum length allowed for partcipating entities
        /// </summary>
        public const int NAME_MAX_LENGTH = 60;

        /// <summary>
        /// Member variable for <see cref="Name"/> property
        /// </summary>
        private string m_Name = string.Empty;

        /// <summary>
        /// Maximum length of standard abbreviation
        /// </summary>
        public readonly ushort m_Abbreviation_Max_Length;

        /// <summary>
        /// The type of abbreviation length.
        /// </summary>
        public readonly AbbreviationLengthType m_AbbreviationLengthType;

        /// <summary>
        /// The regex to check for a valid abbreviation.
        /// </summary>
        public readonly string m_AbbreviationValidRegex;

        /// <summary>
        /// The regex to check for a valid name.
        /// </summary>
        public readonly string m_NameValidRegex;

        /// <summary>
        /// Member variable for <see cref="Abbreviation"/> property
        /// </summary>
        private string m_Abbreviation = string.Empty;
       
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

                if (!AbbreviationValid(value, m_Abbreviation_Max_Length, m_AbbreviationLengthType, m_AbbreviationValidRegex))
                    throw new ArgumentException("Abbreviation");
                m_Abbreviation = value;
            }
        }

        /// <summary>
        /// Validate abbreviation
        /// </summary>
        /// <param name="abbreviation">Abbreviation to validate</param>
        /// <param name="length">Length abbreviation must be</param>
        /// <returns>Result of check</returns>
        protected bool AbbreviationValid(string abbreviation, ushort length, AbbreviationLengthType lengthType, string abbreviationRegex)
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

        /// <summary>
        /// Full name of the nation
        /// </summary>
        public string Name
        {
            get
            {
                return m_Name;
            }
            set
            {
                value = value.Trim();
                if (NameContainsIlegalCharacters(value, m_NameValidRegex))
                    throw new ArgumentException("Name");
                m_Name = value;
            }
        }

        /// <summary>
        /// Checks that the name doesn't contain invalid characters
        /// </summary>
        /// <param name="name">Name to check</param>
        /// <returns>Result of test</returns>
        private bool NameContainsIlegalCharacters(string name, string nameRegex)
        {
            var regEx = new Regex(nameRegex);
            var result = !regEx.IsMatch(name);
            return result;
        }

        /// <summary>
        /// Type of participating entity
        /// </summary>
        public ParticipatingEntityType Type { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="abbreviation"></param>
        protected ParticipatingEntity(int id, string name, ushort abbreviationLength, AbbreviationLengthType abbreviationLengthType, string abbreviationValidRegex, ParticipatingEntityType type, string nameValidRegex)
            : base(id)
        {
            m_Abbreviation_Max_Length = abbreviationLength;
            m_AbbreviationLengthType = abbreviationLengthType;
            m_AbbreviationValidRegex = abbreviationValidRegex;
            m_NameValidRegex = nameValidRegex;
            Name = name;
        }

        /// <summary>
        /// Entity framework constructor
        /// </summary>
        protected ParticipatingEntity(ushort abbreviationLength, AbbreviationLengthType abbreviationLengthType, string abbreviationValidRegex, ParticipatingEntityType type, string nameValidRegex)
        {
            m_Abbreviation_Max_Length = abbreviationLength;
            m_AbbreviationLengthType = abbreviationLengthType;
            m_AbbreviationValidRegex = abbreviationValidRegex;
            m_NameValidRegex = nameValidRegex;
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

    /// <summary>
    /// Type of participating entity
    /// </summary>
    public enum ParticipatingEntityType : byte 
    {
        Nation = 0,
        NatoBody = 1,
        NonNatoAgency = 2,
        NatoAgency = 3,
        SupportStaff = 4
    }
}
