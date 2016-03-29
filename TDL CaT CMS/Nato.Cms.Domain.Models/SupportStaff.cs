using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a support staff group.
    /// </summary>
    public class SupportStaff : DocumentOwner
    {
        /// <summary>
        /// The length of the abbreviation.
        /// </summary>
        public const int ABBREVIATION_LENGTH = 5;

        /// <summary>
        /// The method to use when validating the abbreviation length.
        /// </summary>
        private const AbbreviationLengthType ABBREVIATION_LENGTH_TYPE = AbbreviationLengthType.Max;

        /// <summary>
        /// Regular expression to validate abbreviations.
        /// </summary>
        public const string VALID_ABBREVIATION_CHARACTERS_REGULAR_EXPRESSION = "^[A-Z0-9]+$";

        /// <summary>
        /// Regular expression to validate name
        /// </summary>
        public const string VALID_NAME_CHARACTERS_REGULAR_EXPRESSION = "^[-a-zA-Z0-9/& ]+$";

        /// <summary>
        /// Constructor for EF
        /// </summary>
        protected SupportStaff()
            : this(string.Empty)
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name"></param>
        public SupportStaff(string name, int id = default(int))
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
        /// Gets the name of the support staff group.
        /// </summary>
        /// <returns>The name of the support staff group.</returns>
        public override string ToString()
        {
            return Name;
        }
    }
}
