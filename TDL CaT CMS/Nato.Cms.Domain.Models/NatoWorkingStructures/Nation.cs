using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Validators;

namespace Nato.Cms.Domain.Models.NatoWorkingStructures
{
    /// <summary>
    /// Represents a Nation within the domain model.
    /// </summary>
    public class Nation : DocumentOwner
    {
        /// <summary>
        /// The maximum length for <see cref="DocumentOwner.Abbreviation"/>.
        /// </summary>
        public const ushort AbbreviationLength = 3;

        /// <summary>
        /// Regular expression to validate <see cref="DocumentOwner.Abbreviation"/>.
        /// </summary>
        public const string AbbreviationCharactersRegex = "^[A-Z]+$";

        /// <summary>
        /// Length of <see cref="ShortAbbreviation"/>.
        /// </summary>
        public const ushort ShortAbbreviationLength = 2;

        /// <summary>
        /// Regular expression to validate <see cref="NatoWorkingStructure.Name"/>.
        /// </summary>
        private const string NameCharactersRegex = "^[a-zA-Z ]+$";

        /// <summary>
        /// The type of <see cref="AbbreviationLengthType"/> to use.
        /// </summary>
        private const AbbreviationLengthType LengthType = AbbreviationLengthType.Required;

        /// <summary>
        /// Member variable for <see cref="ShortAbbreviation"/> property.
        /// </summary>
        private string _shortAbbreviation = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="Nation"/> class.
        /// </summary>
        /// <param name="name">Name for the nation.</param>
        /// <param name="id">Database ID for the nation.</param>
        public Nation(string name, int id = default(int))
            : base(name, id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Nation"/> class.
        /// </summary>
        /// <remarks>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks.
        /// </remarks>
        protected Nation()
        {
        }

        /// <summary>
        /// Gets or sets the shortened <see cref="DocumentOwner.Abbreviation"/>.
        /// </summary>
        public string ShortAbbreviation
        {
            get
            {
                return _shortAbbreviation;
            }

            set
            {
                var trimValue = value.Trim();

                var abbreviationValidator = new AbbreviationValidator(
                    ShortAbbreviationLength,
                    AbbreviationLengthType,
                    AbbreviationValidRegex);
                if (!abbreviationValidator.Validate(trimValue))
                {
                    throw new ModelInvalidException(
                        nameof(ShortAbbreviation),
                        $"Incorrect Short Abbreviation format.");
                }

                _shortAbbreviation = trimValue;
            }
        }

        /// <summary>
        /// Gets or sets the list of <see cref="Community"/> for this <see cref="Nation"/>.
        /// </summary>
        public virtual ICollection<Community> Communities { get; set; } = new List<Community>();

        /// <summary>
        /// Gets or sets the list of <see cref="Releasability"/> for this <see cref="Nation"/>.
        /// </summary>
        /// <remarks>
        /// Required for EF to solve the many to many between Nation and Releasability.
        /// </remarks>
        public virtual ICollection<Releasability> Releasabilities { get; set; }

        /// <summary>
        /// Gets a value indicating whether the nation is part of the NATO <see cref="Community"/>.
        /// </summary>
        public bool IsNatoNation => Communities.Any(community => community.IsNatoCommunity);

        /// <summary>
        /// Gets a value indicating whether the entity can cast votes.
        /// </summary>
        /// <remarks><see cref="Nation"/>s can vote if they are a <see cref="IsNatoNation"/>.</remarks>
        public override bool CanVote => IsNatoNation;

        /// <summary>
        /// Gets the regex to check for a valid <see cref="NatoWorkingStructure.Name"/>.
        /// </summary>
        protected override string NameValidRegex => NameCharactersRegex;

        /// <summary>
        /// Gets the maximum length of <see cref="DocumentOwner.Abbreviation"/>.
        /// </summary>
        protected override ushort AbbreviationMaxLength => AbbreviationLength;

        /// <summary>
        /// Gets the type of length for the <see cref="DocumentOwner.Abbreviation"/>.
        /// </summary>
        protected override AbbreviationLengthType AbbreviationLengthType => LengthType;

        /// <summary>
        /// Gets the regex to check for a valid <see cref="DocumentOwner.Abbreviation"/>.
        /// </summary>
        protected override string AbbreviationValidRegex => AbbreviationCharactersRegex;

        /// <summary>
        /// Checks to see if this <see cref="Nation"/> belongs to the passed <see cref="Releasability"/>.
        /// </summary>
        /// <param name="releasability">The <see cref="Releasability"/> to check if this <see cref="Nation"/> is a part of.</param>
        /// <returns>True if the <see cref="Nation"/> is in the <see cref="Releasability"/>, false otherwise.</returns>
        public bool IsInReleasability(Releasability releasability)
        {
            return Communities.Any(community => releasability.Communities.Contains(community) || releasability.Nations.Contains(this));
        }
    }
}
