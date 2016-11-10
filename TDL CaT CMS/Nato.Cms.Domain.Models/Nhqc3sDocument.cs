using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents an NHQC3S document
    /// </summary>
    public class Nhqc3sDocument : ImsDocument
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sDocument"/> class.
        /// </summary>
        /// <param name="originatingUser">User that created the document</param>
        /// <param name="documentNumberBase">Immutable part of the document number</param>
        /// <param name="originator">Originator of the document</param>
        /// <param name="type">Type of document</param>
        /// <param name="id">Id of the document</param>
        /// <param name="sequentialNumber">Sequential number of the document</param>
        /// <param name="year">Year document was generated</param>
        /// <param name="targetSubstructure">Group document is being submitted to</param>
        /// <param name="branch">Branch document is from</param>
        public Nhqc3sDocument(
            Branch branch,
            int sequentialNumber,
            int year,
            Group targetSubstructure,
            User originatingUser,
            string documentNumberBase,
            DocumentOwner originator,
            DocumentType type,
            int id = default(int))
            : base(targetSubstructure, originatingUser, documentNumberBase, originator, type, id)
        {
            Year = year;
            Number = sequentialNumber;
            Branch = branch;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sDocument"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework purposes.</remarks>
        protected Nhqc3sDocument()
        {
        }

        /// <summary>
        /// Gets the year of the document
        /// </summary>
        public int Year { get; private set; }

        /// <summary>
        /// Gets the sequential number of the document
        /// </summary>
        public int Number { get; private set; }

        /// <summary>
        /// Gets the NATO HQ branch the document is from
        /// </summary>
        public virtual Branch Branch { get; private set; }

        /// <summary>
        /// Gets the <see cref="DocumentType"/> as a <see cref="PaperType"/>.
        /// </summary>
        public override PaperType PaperType => PaperType.NHQC3S;

        /// <summary>
        /// Checks whether a <see cref="User"/> can start a collaboration on the document.
        /// </summary>
        /// <param name="user">User to determine whether can start a collaboration on the document.</param>
        /// <returns>Boolean value as to whether the user can start a collaboration on the document.</returns>
        public override bool CanStartCollaborationOnDocument(User user)
        {
            return OriginatingUser.Id == user.Id;
        }
    }
}
