using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents an entity that falls within NATO working structure.
    /// </summary>
    /// <remarks>Examples include Nations, Strategic commands and internal and external agencies</remarks>
    public abstract class NatoWorkingStructureEntity : DataStoreEntityBase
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
        /// The regex to check for a valid name.
        /// </summary>
        public readonly string m_NameValidRegex;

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
        /// Constructor
        /// </summary>
        /// <param name="name">Name of the nato working structure entity</param>
        /// <param name="nameValidRegex">Regex for validating name</param>
        /// <param name="id">Database id of the working structure entity</param>
        protected NatoWorkingStructureEntity(string name, string nameValidRegex, int id):base(id)          
        {
            m_NameValidRegex = nameValidRegex;
            if (!string.IsNullOrEmpty(name))
            {
                Name = name;
            }          
        }

        /// <summary>
        /// Gets the name of the entity.
        /// </summary>
        /// <returns>The Name property of the structure entity.</returns>
        public override string ToString()
        {
            return Name;
        }
    }
}
