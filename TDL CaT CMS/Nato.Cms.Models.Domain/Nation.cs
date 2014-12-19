using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Responsible for representing a Nation within the Domain model 
    /// </summary>
    public class Nation:DataStoreEntityBase<Nation,int>
    {
        /// <summary>
        /// Regualar expression that validates Nations abbreviations   
        /// </summary>
        public const string VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION = "^[A-Z]+$";

        /// <summary>
        /// Regular expression to validate Nation name
        /// </summary>
        public const string VALID_NATION_NAME_CHARACTERS_REGULAR_EXPRESSION = "^[a-zA-Z ]+$";

        /// <summary>
        /// Length of standard abbreviation
        /// </summary>
        public const ushort ABBREVIATION_LENGTH = 3;

        /// <summary>
        /// Length of short abbreviation
        /// </summary>
        public const ushort SHORT_ABBREVIATION_LENGTH = 2;

        /// <summary>
        /// Member variable for <see cref="Name"/> property
        /// </summary>
        private string m_Name = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Abbreviation"/> property
        /// </summary>
        private string m_Abbreviation = string.Empty;

        /// <summary>
        /// Member variable for <see cref="ShortAbbreviation"/> property
        /// </summary>
        private string m_ShortAbbreviation = string.Empty;

        /// <summary>
        /// Member variable for <see cref="CommunityId"/> property
        /// </summary>
        private int m_CommunityId;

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
                if(NameContainsIlegalCharacters(value))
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
            var regEx = new Regex(VALID_NATION_NAME_CHARACTERS_REGULAR_EXPRESSION);
            var result = !regEx.IsMatch(name);            
            return result;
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
                
                if (!AbbreviationValid(value,ABBREVIATION_LENGTH))
                    throw new ArgumentException("Abbreviation");
                m_Abbreviation = value;
            }

        }

        /// <summary>
        /// Shortened abbreviation of the the nations name
        /// </summary>
        public string ShortAbbreviation
        {
            get
            {
                return m_ShortAbbreviation;
            }
            set
            {

                value = value.Trim();
                if (!AbbreviationValid(value, SHORT_ABBREVIATION_LENGTH))
                    throw new ArgumentException("ShortAbbreviation");
                m_ShortAbbreviation = value;
            }
        }

        /// <summary>
        /// ID of the community this nation belongs to
        /// </summary>
        public int CommunityId {
            get
            {
                return m_CommunityId;
            }
            set
            {
                m_CommunityId = value;
            }
        }

        /// <summary>
        /// Navigation property to community this nation belongs to
        /// </summary>
        public virtual Community Community { get; set; }

        /// <summary>
        /// Validate abbreviation
        /// </summary>
        /// <param name="abbreviation">Abbreviation to validate</param>
        /// <param name="length">Length abbreviation must be</param>
        /// <returns>Result of check</returns>
        private bool AbbreviationValid(string abbreviation, ushort length)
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
            var regEx = new Regex(VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION);
            return regEx.IsMatch(abbreviation);
        }

        /// <summary>
        /// Required for EF to solve the many to many between Nation and Releasability
        /// </summary>
        public virtual ICollection<Releasability> Releasabilities { get; set; }

        /// <summary>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks!
        /// </summary>
        protected Nation()
        {

        }
        
        /// <summary>
        /// Constructor for Nation
        /// </summary>
        /// <param name="name">Name of Nation</param>
        public Nation(string name,int id =default(int)):base(id)
        {
            Name = name;
        }
    }
}
