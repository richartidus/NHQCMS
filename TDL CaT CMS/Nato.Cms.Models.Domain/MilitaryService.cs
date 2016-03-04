using System;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Models.Domain.Validators;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a service for a military entity.
    /// </summary>
    public class MilitaryService : DataStoreEntityBase
    {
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
        public string Name { get; set; }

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
                value = value.Trim();

                var abbreviationValidator = new AbbreviationValidator(
                    AbbreviationLength,
                    LengthType,
                    AbbreviationRegex);
                if (!abbreviationValidator.Validate(value))
                {
                    throw new ArgumentException(nameof(Abbreviation));
                }

                _abbreviation = value;
            }
        }
    }
}
