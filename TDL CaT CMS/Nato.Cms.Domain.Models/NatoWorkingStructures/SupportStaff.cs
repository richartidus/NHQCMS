using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.NatoWorkingStructures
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
        /// The maximum length for <see cref="DocumentOwner.Abbreviation"/>.
        /// </summary>
        public const int AbbreviationLength = 5;

        /// <summary>
        /// Regular expression to validate <see cref="DocumentOwner.Abbreviation"/>.
        /// </summary>
        public const string AbbreviationCharactersRegex = "^[A-Z0-9]+$";

        /// <summary>
        /// Regular expression to validate <see cref="NatoWorkingStructure.Name"/>.
        /// </summary>
        public const string NameCharactersRegex = "^[-a-zA-Z0-9/& ]+$";

        /// <summary>
        /// The type of <see cref="AbbreviationLengthType"/> to use.
        /// </summary>
        private const AbbreviationLengthType LengthType = AbbreviationLengthType.Max;

        /// <summary>
        /// Initializes a new instance of the <see cref="SupportStaff"/> class.
        /// </summary>
        /// <param name="name">Name for the support staff team.</param>
        /// <param name="abbreviation">The abbreviation for the <see cref="SupportStaff"/>.</param>
        /// <param name="id">Database ID for the support staff team.</param>
        public SupportStaff(string name, string abbreviation, int id = default(int))
            : base(name, id)
        {
            Abbreviation = abbreviation;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SupportStaff"/> class.
        /// </summary>
        /// <remarks>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks.
        /// </remarks>
        protected SupportStaff()
        {
        }

        /// <summary>
        /// Gets a value indicating whether the entity can cast votes.
        /// </summary>
        /// <remarks><see cref="SupportStaff"/> can never vote.</remarks>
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
