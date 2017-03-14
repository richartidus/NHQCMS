using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.NatoWorkingStructures
{
    /// <summary>
    /// Represents a contributing entity within the CMS which are part of NATO.
    /// </summary>
    public class NatoBody : DocumentOwner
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
        /// Initializes a new instance of the <see cref="NatoBody"/> class.
        /// </summary>
        /// <param name="name">Name for the body.</param>
        /// <param name="id">Database ID for the body.</param>
        public NatoBody(string name, int id = default(int))
            : base(name, id)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NatoBody"/> class.
        /// </summary>
        /// <remarks>
        /// Constructor used for loading from EF. Cannot be private or lazy loading breaks.
        /// </remarks>
        protected NatoBody()
        {
        }

        /// <summary>
        /// Gets or sets the associated <see cref="NatoAgency"/> entities.
        /// </summary>
        public virtual ICollection<NatoAgency> NatoAgencies { get; set; }

        /// <summary>
        /// Gets or sets the associated <see cref="OfficeSymbol"/> entities.
        /// </summary>
        /// <remarks>Required for EF to solve the many to many to <see cref="OfficeSymbol"/> entities.</remarks>
        public virtual ICollection<OfficeSymbol> OfficeSymbols { get; set; }

        /// <summary>
        /// Gets a value indicating whether the entity can cast votes.
        /// </summary>
        /// <remarks><see cref="NatoBody"/> entities can always vote.</remarks>
        public override bool CanVote => true;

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
        /// Ensures that the NATO Body can be archived.
        /// </summary>
        /// <returns>Boolean value indicating whether the NATO Body can be archived.</returns>
        public bool CanArchive()
        {
            return NatoAgencies.All(agency => agency.Archived);
        }
    }
}
