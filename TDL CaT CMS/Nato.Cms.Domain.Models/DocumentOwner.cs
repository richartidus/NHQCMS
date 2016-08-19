using System.Collections.Generic;
using System.Text.RegularExpressions;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Validators;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Document owners are entities who can produce documents within the CMS.
    /// </summary>
    public abstract class DocumentOwner : DataStoreEntityBase
    {
        /// <summary>
        /// Maximum length allowed for <see cref="Name"/>.
        /// </summary>
        public const int NameMaxLength = 60;

        /// <summary>
        /// Member variable for <see cref="Abbreviation"/> property.
        /// </summary>
        private string _abbreviation = string.Empty;

        /// <summary>
        /// Member variable for <see cref="Name"/>.
        /// </summary>
        private string _name = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOwner"/> class.
        /// </summary>
        /// <param name="name">Name of the document owner.</param>
        /// <param name="id">Database id of the document owner.</param>
        protected DocumentOwner(string name, int id)
            : base(id)
        {
            if (!string.IsNullOrEmpty(name))
            {
                Name = name;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOwner"/> class.
        /// </summary>
        /// <remarks>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks.
        /// </remarks>
        protected DocumentOwner()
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
        /// Gets or sets the abbreviation of the owner.
        /// </summary>
        public string Abbreviation
        {
            get
            {
                return _abbreviation;
            }

            set
            {
                value = value.Trim();

                var abbreviationValidator = new AbbreviationValidator(
                    AbbreviationMaxLength,
                    AbbreviationLengthType,
                    AbbreviationValidRegex);
                if (!abbreviationValidator.Validate(value))
                {
                    throw new ModelInvalidException(
                        nameof(Abbreviation),
                        $"{nameof(Abbreviation)} cannot contain illegal characters.");
                }

                _abbreviation = value;
            }
        }

        /// <summary>
        /// Gets the maximum length of <see cref="Abbreviation"/>.
        /// </summary>
        protected abstract ushort AbbreviationMaxLength { get; }

        /// <summary>
        /// Gets the type of length for the <see cref="Abbreviation"/>.
        /// </summary>
        protected abstract AbbreviationLengthType AbbreviationLengthType { get; }

        /// <summary>
        /// Gets the regex to check for a valid <see cref="Abbreviation"/>.
        /// </summary>
        protected abstract string AbbreviationValidRegex { get; }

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
