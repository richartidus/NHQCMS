using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Validators;

namespace Nato.Cms.Domain.Models.NatoWorkingStructures
{
    /// <summary>
    /// Document owners are entities who can produce documents within the CMS.
    /// </summary>
    public abstract class DocumentOwner : NatoWorkingStructure
    {
        /// <summary>
        /// Member variable for <see cref="Abbreviation"/> property.
        /// </summary>
        private string _abbreviation = string.Empty;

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
                var viewValue = value.Trim();

                var abbreviationValidator = new AbbreviationValidator(
                    AbbreviationMaxLength,
                    AbbreviationLengthType,
                    AbbreviationValidRegex);
                if (!abbreviationValidator.Validate(viewValue))
                {
                    throw new ModelInvalidException(
                        nameof(Abbreviation),
                        $"Incorrect {nameof(Abbreviation)} format.");
                }

                _abbreviation = viewValue;
            }
        }

        /// <summary>
        /// Gets a value indicating whether the entity can cast votes.
        /// </summary>
        public abstract bool CanVote { get; }

        /// <summary>
        /// Gets or sets the <see cref="User"/> that owns the document.
        /// </summary>
        public virtual User Owner { get; set; }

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
    }
}
