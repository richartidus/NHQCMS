using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a support staff team.
    /// </summary>
    public class SupportStaff : DocumentOwner
    {
        /// <summary>
        /// The length of the abbreviation.
        /// </summary>
        public const int AbbreviationLength = 5;

        /// <summary>
        /// Regular expression to validate abbreviations.
        /// </summary>
        public const string ValidAbbreviationCharactersRegularExpression = "^[A-Z0-9]+$";

        /// <summary>
        /// Regular expression to validate name.
        /// </summary>
        public const string ValidNameCharactersRegularExpression = "^[-a-zA-Z0-9/& ]+$";

        /// <summary>
        /// The method to use when validating the abbreviation length.
        /// </summary>
        private const AbbreviationLengthType AbbreviationLengthType = Enums.AbbreviationLengthType.Max;

        /// <summary>
        /// Initializes a new instance of the <see cref="SupportStaff"/> class.
        /// </summary>
        /// <param name="name">Name for the support staff team.</param>
        /// <param name="id">Database ID for the support staff team.</param>
        public SupportStaff(string name, int id = default(int))
            : base(
                name,
                AbbreviationLength,
                AbbreviationLengthType,
                ValidAbbreviationCharactersRegularExpression,
                ValidNameCharactersRegularExpression,
                id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SupportStaff"/> class.
        /// </summary>
        /// <remarks>Constructor for Entity Framework.</remarks>
        protected SupportStaff()
            : this(string.Empty)
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="Group"/> the support staff works for.
        /// </summary>
        public virtual Group Group { get; set; }

        /// <summary>
        /// Gets the name of the support staff team.
        /// </summary>
        /// <returns>The name of the support staff team.</returns>
        public override string ToString()
        {
            return Name;
        }
    }
}
