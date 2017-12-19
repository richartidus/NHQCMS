using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.NatoWorkingStructures
{
    /// <summary>
    /// Represents a Non-NATO multinational organisation entity.
    /// </summary>
    public class MultinationalOrganisation : DocumentOwner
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
        /// Regular expression to validate <see cref="NatoWorkingStructure.Name"/>.
        /// </summary>
        public const string NameCharactersRegex = "^[a-zA-Z0-9 ]+$";

        /// <summary>
        /// The type of <see cref="AbbreviationLengthType"/> to use.
        /// </summary>
        private const AbbreviationLengthType LengthType = AbbreviationLengthType.Required;

        /// <summary>
        /// Initializes a new instance of the <see cref="MultinationalOrganisation"/> class.
        /// </summary>
        /// <param name="name">Name for the <see cref="MultinationalOrganisation"/>.</param>
        /// <param name="abbreviation">The abbreviation for the <see cref="MultinationalOrganisation"/>.</param>
        /// <param name="id">Database ID for the <see cref="MultinationalOrganisation"/>.</param>
        public MultinationalOrganisation(string name, string abbreviation, int id = default(int))
            : base(name, id)
        {
            Abbreviation = abbreviation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MultinationalOrganisation"/> class.
        /// </summary>
        /// <remarks>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks.
        /// </remarks>
        protected MultinationalOrganisation()
        {
        }

        /// <summary>
        /// Gets a value indicating whether the entity can cast votes.
        /// </summary>
        /// <remarks><see cref="MultinationalOrganisation"/> can never vote.</remarks>
        public override bool CanVote => false;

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
    }
}
