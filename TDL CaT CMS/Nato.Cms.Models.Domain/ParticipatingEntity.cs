using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Participating Entities are either Nations or agencies that particpate in the system
    /// </summary>
    public abstract class ParticipatingEntity<TParticipatingEntity> : DataStoreEntityBase<TParticipatingEntity, int> where TParticipatingEntity : DataStoreEntityBase<TParticipatingEntity, int>
    {
        /// <summary>
        /// Member variable for <see cref="Name"/> property
        /// </summary>
        private string m_Name = string.Empty;

        /// <summary>
        /// Length of standard abbreviation
        /// </summary>
        public readonly ushort m_Abbreviation_Length;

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

                if (!AbbreviationValid(value, m_Abbreviation_Length))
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
        protected bool AbbreviationValid(string abbreviation, ushort length)
        {
            return AbbreviationCharactersValid(abbreviation)
                && abbreviation.Length == length;
        }

        /// <summary>
        /// Checks that abbreviation doesn't contain invalid characters
        /// </summary>
        /// <param name="abbreviation">Abbreviation to check</param>
        /// <returns>Result of character check</returns>
        private bool AbbreviationCharactersValid(string abbreviation)
        {
            var regEx = new Regex(ParticipatingEntity.VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION);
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
                if (NameContainsIlegalCharacters(value))
                    throw new ArgumentException("Name");
                m_Name = value;
            }
        }

        /// <summary>
        /// Checks that the name doesn't contain invalid characters
        /// </summary>
        /// <param name="name">Name to check</param>
        /// <returns>Result of test</returns>
        private bool NameContainsIlegalCharacters(string name)
        {
            var regEx = new Regex(ParticipatingEntity.VALID_NATION_NAME_CHARACTERS_REGULAR_EXPRESSION);
            var result = !regEx.IsMatch(name);
            return result;
        }
        /// <summary>
        /// Type of particpating entity
        /// </summary>
        public PartcipatingEntityType Type { get; set; }


        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="abbreviation"></param>
        protected ParticipatingEntity(int id, string name, ushort abbreviationLength, PartcipatingEntityType type)
            : base(id)
        {
            m_Abbreviation_Length = abbreviationLength;
            Name = name;
        }

        /// <summary>
        /// Entity framework constructor
        /// </summary>
        protected ParticipatingEntity()
        {

        }
    }

    public static class ParticipatingEntity
    {
        /// <summary>
        /// Regualar expression that validates Nations abbreviations   
        /// </summary>
        public const string VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION = "^[A-Z]+$";

        /// <summary>
        /// Regular expression to validate Nation name
        /// </summary>
        public const string VALID_NATION_NAME_CHARACTERS_REGULAR_EXPRESSION = "^[a-zA-Z ]+$";
    }

    /// <summary>
    /// Type of participating entity
    /// </summary>
    public enum PartcipatingEntityType : byte 
    {
        Nation= 0,
        NatoEntity= 1,
        NonNatoEntity= 2,
    }
}
