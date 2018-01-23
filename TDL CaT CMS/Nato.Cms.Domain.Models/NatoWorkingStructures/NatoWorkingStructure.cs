using System.Text.RegularExpressions;
using Nato.Cms.Domain.Models.Exceptions;

namespace Nato.Cms.Domain.Models.NatoWorkingStructures
{
    /// <summary>
    /// Represents a structure that operates within NATO.
    /// </summary>
    public abstract class NatoWorkingStructure : DataStoreEntityBase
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
        /// Initializes a new instance of the <see cref="NatoWorkingStructure"/> class.
        /// </summary>
        /// <param name="id">Data store ID for the entity.</param>
        protected NatoWorkingStructure(int id)
            : base(id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoWorkingStructure"/> class.
        /// </summary>
        /// <remarks>Constructor used for lazy loading from EF.</remarks>
        protected NatoWorkingStructure()
        {
        }

        /// <summary>
        /// Gets or sets the name of the entity.
        /// </summary>
        public string Name
        {
            get
            {
                return _name;
            }

            set
            {
                var trimValue = value.Trim();

                if (NameContainsIllegalCharacters(trimValue))
                {
                    throw new ModelInvalidException(nameof(Name), $"{nameof(Name)} cannot contain illegal characters.");
                }

                _name = trimValue;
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
        /// <returns>Result of test.</returns>
        private bool NameContainsIllegalCharacters(string name)
        {
            var regEx = new Regex(NameValidRegex);
            return regEx.IsMatch(name) == false;
        }
    }
}
