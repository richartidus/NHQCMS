using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Validators;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Responsible for representing a Nation within the Domain model.
    /// </summary>
    public class Nation : DocumentOwner
    {
        /// <summary>
        /// Length of standard abbreviation.
        /// </summary>
        public const ushort AbbreviationLength = 3;

        /// <summary>
        /// Length of short abbreviation.
        /// </summary>
        public const ushort ShortAbbreviationLength = 2;

        /// <summary>
        /// Regular expression to use when validating abbreviations.
        /// </summary>
        public const string ValidAbbreviationCharactersRegularExpression = "^[A-Z]+$";

        /// <summary>
        /// Regular expression to validate name.
        /// </summary>
        public const string ValidNameCharactersRegularExpression = "^[a-zA-Z ]+$";

        /// <summary>
        /// The type of abbreviation length to use.
        /// </summary>
        private const AbbreviationLengthType LengthType = AbbreviationLengthType.Required;

        /// <summary>
        /// Member variable for <see cref="ShortAbbreviation"/> property.
        /// </summary>
        private string _shortAbbreviation = string.Empty;

        /// <summary>
        /// Initializes a new instance of the <see cref="Nation"/> class.
        /// </summary>
        /// <param name="name">Name of Nation.</param>
        /// <param name="id">Database ID of the Nation.</param>
        public Nation(string name, int id = default(int))
            : base(
                name,
                AbbreviationLength,
                LengthType,
                ValidAbbreviationCharactersRegularExpression,
                ValidNameCharactersRegularExpression,
                id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Nation"/> class.
        /// </summary>
        /// <remarks>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks!
        /// </remarks>
        protected Nation()
            : this(string.Empty)
        {
        }

        /// <summary>
        /// Gets or sets shortened abbreviation of the the nations name.
        /// </summary>
        public string ShortAbbreviation
        {
            get
            {
                return _shortAbbreviation;
            }

            set
            {
                value = value.Trim();

                var abbreviationValidator = new AbbreviationValidator(
                    ShortAbbreviationLength,
                    LengthType,
                    ValidAbbreviationCharactersRegularExpression);
                if (!abbreviationValidator.Validate(value))
                {
                    throw new ArgumentException("ShortAbbreviation");
                }

                _shortAbbreviation = value;
            }
        }

        /// <summary>
        /// Gets or sets the list of Communities for this Nation.
        /// </summary>
        public virtual ICollection<Community> Communities { get; set; } = new List<Community>();

        /// <summary>
        /// Gets or sets releasabilities the nation belongs to.
        /// </summary>
        /// <remarks>
        /// Required for EF to solve the many to many between Nation and Releasability.
        /// </remarks>
        public virtual ICollection<Releasability> Releasabilities { get; set; }

        /// <summary>
        /// Gets whether the nation is part of the NATO community.
        /// </summary>
        public bool IsNatoNation => Communities.Any(community => community.IsNatoCommunity);

        /// <summary>
        /// Checks to see if this nationality belongs to the passed releasability.
        /// </summary>
        /// <param name="releasability">The releasability to check if this nation is a part of.</param>
        /// <returns>True if the nation is in the releasability, false otherwise.</returns>
        public bool IsInReleasability(Releasability releasability)
        {
            return Communities.Any(community => releasability.Communities.Contains(community) || releasability.Nations.Contains(this));
        }

        /// <summary>
        /// Returns the nations name.
        /// </summary>
        /// <returns>The name of the nation.</returns>
        public override string ToString()
        {
            return Name;
        }
    }
}
