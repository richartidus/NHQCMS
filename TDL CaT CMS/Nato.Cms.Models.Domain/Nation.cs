using System;
using System.Collections.Generic;
using System.Linq;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Responsible for representing a Nation within the Domain model
    /// </summary>
    public class Nation : DocumentOwner
    {
        /// <summary>
        /// Length of standard abbreviation
        /// </summary>
        public const ushort ABBREVIATION_LENGTH = 3;

        /// <summary>
        /// Length of short abbreviation
        /// </summary>
        public const ushort SHORT_ABBREVIATION_LENGTH = 2;

        /// <summary>
        /// The type of abbreviation length to use.
        /// </summary>
        private const AbbreviationLengthType ABBREVIATION_LENGTH_TYPE = AbbreviationLengthType.Required;

        /// <summary>
        /// Regular expression to use when validating abbreviations.
        /// </summary>
        public const string VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION = "^[A-Z]+$";

        /// <summary>
        /// Regular expression to validate name
        /// </summary>
        public const string VALID_NAME_CHARACTERS_REGULAR_EXPRESSION = "^[a-zA-Z ]+$";

        /// <summary>
        /// Member variable for <see cref="CommunityId"/> property
        /// </summary>
        private int m_CommunityId;

        /// <summary>
        /// Member variable for <see cref="ShortAbbreviation"/> property
        /// </summary>
        private string m_ShortAbbreviation = string.Empty;

        /// <summary>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks!
        /// </summary>
        protected Nation()
            : this(string.Empty)
        {
        }

        /// <summary>
        /// Constructor for Nation
        /// </summary>
        /// <param name="name">Name of Nation</param>
        /// <param name="id">database id of the nation</param>
        public Nation(string name, int id = default(int))
            : base(
                name,
                ABBREVIATION_LENGTH,
                ABBREVIATION_LENGTH_TYPE,
                VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION,
                VALID_NAME_CHARACTERS_REGULAR_EXPRESSION,
                id)
        {
        }

        /// <summary>
        /// Shortened abbreviation of the the nations name
        /// </summary>
        public string ShortAbbreviation
        {
            get
            {
                return m_ShortAbbreviation;
            }

            set
            {
                value = value.Trim();
                if (
                    !AbbreviationValid(
                        value,
                        SHORT_ABBREVIATION_LENGTH,
                        ABBREVIATION_LENGTH_TYPE,
                        VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION))
                {
                    throw new ArgumentException("ShortAbbreviation");
                }

                m_ShortAbbreviation = value;
            }
        }

        /// <summary>
        /// ID of the community this nation belongs to
        /// </summary>
        public int CommunityId
        {
            get { return m_CommunityId; }
            set { m_CommunityId = value; }
        }

        /// <summary>
        /// Navigation property to community this nation belongs to
        /// </summary>
        public virtual Community Community { get; set; }

        /// <summary>
        /// Gets or sets the list of Communities for this Nation.
        /// </summary>
        public virtual ICollection<Community> Communities { get; set; } = new List<Community>();

        /// <summary>
        /// Required for EF to solve the many to many between Nation and Releasability
        /// </summary>
        public virtual ICollection<Releasability> Releasabilities { get; set; }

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
