using System.Text.RegularExpressions;
using Nato.Cms.Domain.Models.Exceptions;

namespace Nato.Cms.Domain.Models.NatoOrganisations
{
    /// <summary>
    /// Represents an organisation that operates within NATO.
    /// </summary>
    public abstract class NatoOrganisation : DataStoreEntityBase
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
        /// Initializes a new instance of the <see cref="NatoOrganisation"/> class.
        /// </summary>
        /// <param name="id">Data store ID for the entity.</param>
        protected NatoOrganisation(int id)
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoOrganisation"/> class.
        /// </summary>
        /// <remarks>
        /// Constructor used for lazy loading from EF.
        /// </remarks>
        protected NatoOrganisation()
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
                    throw new ModelInvalidException(nameof(Name), $"{nameof(Name)} cannot contain illegal characters.");
                }

                _name = value;
            }
        }

        /// <summary>
        /// Gets the <see cref="Name"/> of the entity.
        /// </summary>
        /// <returns><see cref="Name"/> of the structure entity.</returns>
        public override string ToString()
        {
            return Name;
        }

        /// <summary>
        /// Gets the regular expression to validate <see cref="Name"/>.
        /// </summary>
        protected abstract string NameValidRegex { get; }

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
