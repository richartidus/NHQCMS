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
    public class Nation
    {

        /// <summary>
        /// Regualar expression that validates Nations abbreviations   
        /// </summary>
        private const string m_ValidAbbreviationCharactersRegularExpression = "^[A-Z]+$";
        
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
        /// Length of standard abbreviation
        /// </summary>
        private const ushort ABBREVIATION_LENGTH = 3;

        /// <summary>
        /// Length of short abbreviation
        /// </summary>
        private const ushort SHORT_ABBREVIATION_LENGTH = 2;
        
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
            //TODO: Unhardwire
            return false;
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
                if (!AbbreviationValid(value, SHORT_ABBREVIATION_LENGTH))
                    throw new ArgumentException("ShortAbbreviation");

                m_ShortAbbreviation = value;
            }
        }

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
        /// <param name="abbreviation"></param>
        /// <returns></returns>
        private bool AbbreviationCharactersValid(string abbreviation)
        {
            var regEx = new Regex(m_ValidAbbreviationCharactersRegularExpression);
            return regEx.IsMatch(abbreviation);
        }

        /// <summary>
        /// Constructor for Nation
        /// </summary>
        /// <param name="name">Name of Nation</param>
        public Nation(string name)
        {
            Name = name;
        }
    }
}
