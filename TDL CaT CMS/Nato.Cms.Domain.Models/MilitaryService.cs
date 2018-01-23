using System;
using System.Text.RegularExpressions;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Validators;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a service for a military entity.
    /// </summary>
    public class MilitaryService : DataStoreEntityBase
    {
        /// <summary>
        /// Maximum allowed length of <see cref="Name"/>.
        /// </summary>
        public const int NameMaxLength = 20;

        /// <summary>
        /// Regex to use when validating <see cref="Name"/>.
        /// </summary>
        public const string NameRegex = CommonRegex.ALPHA_SPACE_REGULAR_EXPRESSION;

        /// <summary>
        /// Indicates the required length for the <see cref="Abbreviation"/> property.
        /// </summary>
        public const int AbbreviationLength = 2;

        /// <summary>
        /// Regex to use when validating <see cref="Abbreviation"/>.
        /// </summary>
        public const string AbbreviationRegex = CommonRegex.UppercaseAlphaExpression;

        /// <summary>
        /// The type of abbreviation length to use.
        /// </summary>
        private const AbbreviationLengthType LengthType = AbbreviationLengthType.Required;

        /// <summary>
        /// Member variable for <see cref="Name"/>.
        /// </summary>
        private string _name;

        /// <summary>
        /// Member variable for <see cref="Abbreviation"/>.
        /// </summary>
        private string _abbreviation;

        /// <summary>
        /// Initializes a new instance of the <see cref="MilitaryService"/> class.
        /// </summary>
        /// <param name="id">Id of the military service.</param>
        /// <param name="name">Name of the service</param>
        /// <param name="abbreviation">Abbreviation of the service</param>
        public MilitaryService(string name, string abbreviation, int id = default(int))
            : base(id)
        {
            Name = name;
            Abbreviation = abbreviation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MilitaryService"/> class.
        /// </summary>
        /// <remarks>Required by Entity Framework.</remarks>
        protected MilitaryService()
        {
        }

        /// <summary>
        /// Gets or sets the name of the service.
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

                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException($"{nameof(Name)} must contain a value.", nameof(Name));
                }

                if (trimValue.Length > NameMaxLength)
                {
                    throw new ArgumentException($"{nameof(Name)} cannot exceed {NameMaxLength} characters.");
                }

                var regex = new Regex(NameRegex);
                if (!regex.IsMatch(trimValue))
                {
                    throw new ArgumentException($"{nameof(Name)} contains invalid characters.");
                }

                _name = trimValue;
            }
        }

        /// <summary>
        /// Gets or sets the abbreviation of the service.
        /// </summary>
        public string Abbreviation
        {
            get
            {
                return _abbreviation;
            }

            set
            {
                var trimValue = value.Trim();

                var abbreviationValidator = new AbbreviationValidator(
                    AbbreviationLength,
                    LengthType,
                    AbbreviationRegex);
                if (!abbreviationValidator.Validate(trimValue))
                {
                    throw new ArgumentException(nameof(Abbreviation));
                }

                _abbreviation = trimValue;
            }
        }
    }
}
