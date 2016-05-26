using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a support staff team.
    /// </summary>
    /// <remarks>
    /// This entity has a 0:1 relationship with <see cref="Group"/>. This entity should
    /// contain a navigation property to the associated <see cref="Group"/>, however EF
    /// migrations break when it is added. To work out the relationship between the two
    /// entities use the <see cref="Group.SupportStaff"/> property.
    /// </remarks>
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
        /// Gets the name of the support staff team.
        /// </summary>
        /// <returns>The name of the support staff team.</returns>
        public override string ToString()
        {
            return Name;
        }
    }
}
