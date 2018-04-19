using System.Collections.Generic;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models.NatoWorkingStructures
{
    /// <summary>
    /// Represents an additional role, which enables the ability to own <see cref="Document"/>s.
    /// </summary>
    public class AdditionalAccountRole : DocumentOwner
    {
        /// <summary>
        /// The maximum length for <see cref="DocumentOwner.Abbreviation"/>.
        /// </summary>
        public const int AbbreviationLength = 4;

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
        /// Initializes a new instance of the <see cref="AdditionalAccountRole"/> class.
        /// </summary>
        /// <param name="name">Name for the additional role team.</param>
        /// <param name="id">Database ID for the support staff team.</param>
        public AdditionalAccountRole(string name, int id = default(int))
            : base(name, id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AdditionalAccountRole"/> class.
        /// </summary>
        /// <remarks>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks.
        /// </remarks>
        protected AdditionalAccountRole()
        {
        }

        /// <summary>
        /// Gets a value indicating whether the entity can cast votes.
        /// </summary>
        /// <remarks><see cref="AdditionalAccountRole"/> users can vote.</remarks>
        public override bool CanVote => true;

        /// <summary>
        /// Gets or sets the role being held.
        /// </summary>
        public AdditionalRole Role { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Account"/>s that are associated with an <see cref="AdditionalAccountRole"/>.
        /// </summary>
        public virtual ICollection<Account> Accounts { get; set; }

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
