using System;
using System.Text.RegularExpressions;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents an entity that falls within the NATO working structure.
    /// </summary>
    /// <remarks>Examples include Nations, Strategic Commands and internal / external agencies.</remarks>
    public abstract class NatoWorkingStructureEntity : DataStoreEntityBase
    {
        /// <summary>
        /// Maximum length allowed for <see cref="Name"/>.
        /// </summary>
        public const int NameMaxLength = 60;

        /// <summary>
        /// Member variable for <see cref="Name"/>.
        /// </summary>
        private string _name = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoWorkingStructureEntity"/> class.
        /// </summary>
        /// <param name="name">Name of the <see cref="NatoWorkingStructureEntity"/>.</param>
        /// <param name="id">Database id of the <see cref="NatoWorkingStructureEntity"/>.</param>
        protected NatoWorkingStructureEntity(string name, int id)
            : base(id)
        {
            if (!string.IsNullOrEmpty(name))
            {
                Name = name;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoWorkingStructureEntity"/> class.
        /// </summary>
        /// <remarks>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks.
        /// </remarks>
        protected NatoWorkingStructureEntity()
        {
        }

        /// <summary>
        /// Gets or sets the full name of the entity.
        /// </summary>
        public string Name
        {
            get
            {
                return _name;
            }

            set
            {
                value = value.Trim();

                if (NameContainsIllegalCharacters(value, NameValidRegex))
                {
                    throw new ArgumentException(nameof(Name));
                }

                _name = value;
            }
        }

        /// <summary>
        /// Gets the regular expression to validate <see cref="Name"/>.
        /// </summary>
        protected abstract string NameValidRegex { get; }

        /// <summary>
        /// Gets the <see cref="Name"/> of the entity.
        /// </summary>
        /// <returns><see cref="Name"/> of the structure entity.</returns>
        public override string ToString()
        {
            return Name;
        }

        /// <summary>
        /// Checks that <see cref="Name"/> doesn't contain invalid characters.
        /// </summary>
        /// <param name="name">Name to check.</param>
        /// <param name="nameRegex">Regex to use to validate the name.</param>
        /// <returns>Result of test.</returns>
        private static bool NameContainsIllegalCharacters(string name, string nameRegex)
        {
            var regEx = new Regex(nameRegex);
            return regEx.IsMatch(name) == false;
        }
    }
}
