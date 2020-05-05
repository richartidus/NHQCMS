using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Nhqc3sDocumentAttachments;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents nhqc3s document
    /// </summary>
    public class Nhqc3sDocument : ImsDocument
    {
        /// <summary>
        /// <see cref="Nhqc3sDocumentAttachment.Position"/> to use for the first <see cref="Nhqc3sDocumentAttachment"/>
        /// added to <see cref="References"/>, <see cref="Annexes"/> or <see cref="Enclosures"/>.
        /// </summary>
        public const int StartingAttachmentPosition = 1;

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
        /// Gets or sets <see cref="Nhqc3sDocumentReference"/> entities associated with this document.
        /// </summary>
        public virtual ICollection<Nhqc3sDocumentReference> References { get; set; }
            = new List<Nhqc3sDocumentReference>();

        /// <summary>
        /// Gets or sets <see cref="Nhqc3sDocumentAnnex"/> entities associated with this document.
        /// </summary>
        public virtual ICollection<Nhqc3sDocumentAnnex> Annexes { get; set; }
            = new List<Nhqc3sDocumentAnnex>();

        /// <summary>
        /// Gets or sets <see cref="Nhqc3sDocumentEnclosure"/> entities associated with this document.
        /// </summary>
        public virtual ICollection<Nhqc3sDocumentEnclosure> Enclosures { get; set; }
            = new List<Nhqc3sDocumentEnclosure>();

        /// <summary>
        /// Checks whether a <see cref="User"/> can start a collaboration on the document.
        /// </summary>
        /// <param name="user">User to determine whether can start a collaboration on the document.</param>
        /// <returns>Boolean value as to whether the user can start a collaboration on the document.</returns>
        public override bool CanStartCollaborationOnDocument(User user)
        {
            return OriginatingUser.Id == user.Id;
        }

        /// <summary>
        /// Gets the next <see cref="Nhqc3sDocumentAttachment.Position"/> for a new reference being added to
        /// <see cref="References"/>.
        /// </summary>
        /// <returns>Number to use for a new <see cref="Nhqc3sDocumentAttachment"/> within this document.</returns>
        public int GetNextReferencePosition()
        {
            var nextReferencePosition = StartingAttachmentPosition;

            if (References.Any())
            {
                nextReferencePosition = References.Max(nhqc3sDocumentReference => nhqc3sDocumentReference.Position) + 1;
            }

            return nextReferencePosition;
        }

        /// <summary>
        /// Gets the next <see cref="Nhqc3sDocumentAttachment.Position"/> for a new annex being added to
        /// <see cref="Annexes"/>.
        /// </summary>
        /// <returns>Number to use for a new <see cref="Nhqc3sDocumentAttachment"/> within this document.</returns>
        public int GetNextAnnexPosition()
        {
            var nextAnnexPosition = StartingAttachmentPosition;

            if (Annexes.Any())
            {
                nextAnnexPosition = Annexes.Max(nhqc3sDocumentAnnex => nhqc3sDocumentAnnex.Position) + 1;
            }

            return nextAnnexPosition;
        }

        /// <summary>
        /// Gets the next <see cref="Nhqc3sDocumentAttachment.Position"/> for a new enclosure being added to
        /// <see cref="Enclosures"/>.
        /// </summary>
        /// <returns>Number to use for a new <see cref="Nhqc3sDocumentAttachment"/> within this document.</returns>
        public int GetNextEnclosurePosition()
        {
            var nextEnclosurePosition = StartingAttachmentPosition;

            if (Enclosures.Any())
            {
                nextEnclosurePosition = Enclosures.Max(nhqc3sDocumentEnclosure => nhqc3sDocumentEnclosure.Position) + 1;
            }

            return nextEnclosurePosition;
        }

        /// <summary>
        /// Generates a formatted references string.
        /// </summary>
        /// <returns>Formatted references string.</returns>
        public string FormattedReferences()
        {
            var returnValue = new StringBuilder();

            var references = References.OrderBy(reference => reference.Position);
            foreach (var reference in references)
            {
                if (reference.Id != references.Last().Id)
                {
                    returnValue.AppendLine(reference.AttachedRevision.DocumentName);
                }
                else
                {
                    // This is the last reference, don't append a new line.
                    returnValue.Append(reference.AttachedRevision.DocumentName);
                }
            }

            return returnValue.ToString();
        }

        /// <summary>
        /// Generates a formatted annexes string.
        /// </summary>
        /// <returns>Formatted annexes string.</returns>
        public string FormattedAnnexes()
        {
            var returnValue = new StringBuilder();

            var annexes = Annexes.OrderBy(annex => annex.Position);
            foreach (var annex in annexes)
            {
                if (annex.Id != annexes.Last().Id)
                {
                    returnValue.AppendLine(annex.AttachedRevision.DocumentName);
                }
                else
                {
                    // This is the last annex, don't append a new line.
                    returnValue.Append(annex.AttachedRevision.DocumentName);
                }
            }

            return returnValue.ToString();
        }

        /// <summary>
        /// Generates a formatted enclosures string.
        /// </summary>
        /// <returns>Formatted enclosures string.</returns>
        public string FormattedEnclosures()
        {
            var returnValue = new StringBuilder();

            var enclosures = Enclosures.OrderBy(enclosure => enclosure.Position);
            foreach (var enclosure in enclosures)
            {
                if (enclosure.Id != enclosures.Last().Id)
                {
                    returnValue.AppendLine(enclosure.AttachedRevision.DocumentName);
                }
                else
                {
                    // This is the last enclosure, don't append a new line.
                    returnValue.Append(enclosure.AttachedRevision.DocumentName);
                }
            }

            return returnValue.ToString();
        }
    }
}
