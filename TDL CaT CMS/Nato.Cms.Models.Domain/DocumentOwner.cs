using System;
using Nato.Cms.Models.Domain.Validators;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Document owners are a <see cref="NatoWorkingStructureEntity"/>" who can produce documents within the CMS.
    /// </summary>
    public abstract class DocumentOwner : NatoWorkingStructureEntity
    {
        /// <summary>
        /// Maximum length of standard abbreviation.
        /// </summary>
        private readonly ushort _abbreviationMaxLength;

        /// <summary>
        /// The type of abbreviation length.
        /// </summary>
        private readonly AbbreviationLengthType _abbreviationLengthType;

        /// <summary>
        /// The regex to check for a valid abbreviation.
        /// </summary>
        private readonly string _abbreviationValidRegex;

        /// <summary>
        /// Member variable for <see cref="Abbreviation"/> property.
        /// </summary>
        private string _abbreviation = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOwner"/> class.
        /// </summary>
        /// <param name="name">Name of the document owner.</param>
        /// <param name="abbreviationLength">Length of abbreviation.</param>
        /// <param name="abbreviationLengthType">Whether lenghth of abbreviation is max value or require number.</param>
        /// <param name="abbreviationValidRegex">Regex for validating abbreviation of document owner.</param>
        /// <param name="nameValidRegex">Regex for validating name of document owner.</param>
        /// <param name="id">Database id of the document owner.</param>
        protected DocumentOwner(
            string name,
            ushort abbreviationLength,
            AbbreviationLengthType abbreviationLengthType,
            string abbreviationValidRegex,
            string nameValidRegex,
            int id)
            : base(name, nameValidRegex, id)
        {
            _abbreviationMaxLength = abbreviationLength;
            _abbreviationLengthType = abbreviationLengthType;
            _abbreviationValidRegex = abbreviationValidRegex;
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
                    _abbreviationMaxLength,
                    _abbreviationLengthType,
                    _abbreviationValidRegex);
                if (!abbreviationValidator.Validate(value))
                {
                    throw new ArgumentException("Abbreviation");
                }

                _abbreviation = value;
            }
        }
    }

    /// <summary>
    /// Type of abbreviation length.
    /// </summary>
    public enum AbbreviationLengthType
    {
        /// <summary>
        /// Forces length to be equal to the max abbreviation length.
        /// </summary>
        Required = 0,

        /// <summary>
        /// Allows length to be shorted than the max abbreviation length.
        /// </summary>
        Max = 1
    }
}
