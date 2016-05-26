using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents a contributing entity within the CMS which are part of NATO.
    /// </summary>
    public class NatoBody : DocumentOwner
    {
        /// <summary>
        /// Maximum length an abbreviation can be
        /// </summary>
        public const ushort ABBREVIATION_LENGTH = 3;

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
        public const string VALID_NAME_CHARACTERS_REGULAR_EXPRESSION = "^[a-zA-Z0-9 ]+$";

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="name">Name of the entity</param>
        /// <param name="id">Database Id</param>
        public NatoBody(string name, int id = default(int))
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
        /// Entity framework constructor
        /// </summary>
        protected NatoBody()
            : this(string.Empty)
        {
        }

        /// <summary>
        /// Returns the name of the NATO body.
        /// </summary>
        /// <returns>The name of the body.</returns>
        public override string ToString()
        {
            return Name;
        }
    }
}
