using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents an AC322 document
    /// </summary>
    public class Ac322Document : ImsDocument
    {
        /// <summary>
        /// <see cref="Ac322DocumentAttachment.Position"/> to use for the first <see cref="Ac322DocumentAttachment"/>
        /// added to <see cref="References"/>, <see cref="Annexes"/> or <see cref="Enclosures"/>.
        /// </summary>
        public const int StartingAttachmentPosition = 1;

        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322Document"/> class.
        /// </summary>
        /// <param name="originatingUser">User that created the document</param>
        /// <param name="documentNumberBase">Immutable part of the document number</param>
        /// <param name="originator">Originator of the document</param>
        /// <param name="type">Type of document</param>
        /// <param name="id">Id of the document</param>
        /// <param name="subType">Sub Type of document </param>
        /// <param name="owner">Community that owns this document</param>
        /// <param name="targetSubstructure">Group document is being submitted to</param>
        /// <param name="year">Year document was generated</param>
        /// <param name="number">Sequence number for the document</param>
        /// <param name="relatedDocument">The related document, for use by extended ac322 documents</param>
        /// <param name="multiRefs">The additional panels associated with this document</param>
        public Ac322Document(
            int year,
            int number,
            Ac322DocumentSubType subType,
            Community owner,
            Group targetSubstructure,
            User originatingUser,
            string documentNumberBase,
            DocumentOwner originator,
            DocumentType type,
            int id = default(int),
            Ac322Document relatedDocument = null)
            : base(targetSubstructure, originatingUser, documentNumberBase, originator, type, id)
        {
            Year = year;
            Owner = owner;
            Number = number;
            SubType = subType;
            RelatedDocument = relatedDocument;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322Document"/> class.
        /// </summary>
        /// <remarks>Parameterless constructor for Entity Framework purposes.</remarks>
        protected Ac322Document()
        {
        }

        /// <summary>
        /// Gets the year of the document
        /// </summary>
        public int Year { get; private set; }

        /// <summary>
        /// Gets the related Document, for use by Extended Ac322 Documents.
        /// </summary>
        public virtual Ac322Document RelatedDocument { get; private set; }

        /// <summary>
        /// Gets the sequence number for the document
        /// </summary>
        public int Number { get; private set; }

        /// <summary>
        /// Gets the Community that owns this document
        /// </summary>
        public virtual Community Owner { get; private set; }

        /// <summary>
        /// Gets the multiple panels (groups) the document is part of.
        /// </summary>
        public virtual ICollection<Group> MultiRefs { get; private set; }

        /// <summary>
        /// Gets the Capability Team the document is part of.
        /// </summary>
        public virtual Group CapabilityTeam { get; private set; }

        /// <summary>
        /// Gets or sets the Subordinate Group the document is part of.
        /// </summary>
        public virtual Group SubordinateGroup { get; private set; }

        /// <summary>
        /// Gets the subtype of the document
        /// </summary>
        public Ac322DocumentSubType SubType { get; private set; }

        /// <summary>
        /// Gets the <see cref="DocumentType"/> as a <see cref="PaperType"/>.
        /// </summary>
        public override PaperType PaperType => PaperType.AC322;

        /// <summary>
        /// Gets or sets the <see cref="ImsHeaderLogo"/> used on the document.
        /// </summary>
        /// <remarks>Null if the document was not generated from a CMS template.</remarks>
        public virtual ImsHeaderLogo HeaderLogo { get; set; }

        /// <summary>
        /// Gets the header text to use in <see cref="Ac322Document"/>s.
        /// </summary>
        /// <returns>Formatted header text.</returns>
        public string DocumentHeader
        {
            get
            {
                var documentHeaderBuilder = new StringBuilder();

                // Add target substructure parent name if there is one (usually a board-level group).
                if (Group.Parent != null)
                {
                    documentHeaderBuilder
                        .Append(Group.Parent.GetGroupDocumentName())
                        .AppendLine();
                }

                // Add target substructure name.
                documentHeaderBuilder.Append(Group.GetGroupDocumentName());

                // Add capability team name if one is set.
                if (MultiRefs != null)
                {
                    MultiRefs.ToList().ForEach(p =>
                    documentHeaderBuilder
                        .AppendLine()
                        .Append(p.GetGroupDocumentName()));
                }

                // Add capability team name if one is set.
                if (CapabilityTeam != null)
                {
                    documentHeaderBuilder
                        .AppendLine()
                        .Append(CapabilityTeam.GetGroupDocumentName());
                }

                // Add "IN" and subordinate group name with "SESSION" if one is set.
                if (SubordinateGroup != null)
                {
                    documentHeaderBuilder
                        .AppendLine()
                        .AppendLine("IN")
                        .Append($"{SubordinateGroup.GetGroupDocumentName()} SESSION");
                }

                return documentHeaderBuilder.ToString();
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether or not invited <see cref="Nation"/>s are involved with this
        /// document.
        /// </summary>
        public bool Invited { get; set; }

        /// <summary>
        /// Gets or sets <see cref="Ac322DocumentReference"/> entities associated with this document.
        /// </summary>
        public virtual ICollection<Ac322DocumentReference> References { get; set; }
            = new List<Ac322DocumentReference>();

        /// <summary>
        /// Gets or sets <see cref="Ac322DocumentAnnex"/> entities associated with this document.
        /// </summary>
        public virtual ICollection<Ac322DocumentAnnex> Annexes { get; set; }
            = new List<Ac322DocumentAnnex>();

        /// <summary>
        /// Gets or sets <see cref="Ac322DocumentEnclosure"/> entities associated with this document.
        /// </summary>
        public virtual ICollection<Ac322DocumentEnclosure> Enclosures { get; set; }
            = new List<Ac322DocumentEnclosure>();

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
        /// Sets the value of <see cref="CapabilityTeam"/>.
        /// </summary>
        /// <param name="newCapabilityTeam">The new value for <see cref="CapabilityTeam"/>.</param>
        /// <remarks>
        /// - Can be changed to null.
        /// - If set must be a child group of <see cref="ImsDocument.TargetSubstructure"/>.
        /// - When changed the value of <see cref="SubordinateGroup"/> is reset to null.
        /// - Used during header generation.
        /// </remarks>
        public void SetCapabilityTeam(Group newCapabilityTeam)
        {
            // If a value has been provided, ensure it is a child of TargetSubstructure.
            if (newCapabilityTeam != null && Group.Children.Contains(newCapabilityTeam) == false)
            {
                throw new ParentGroupMismatchException(newCapabilityTeam, Group);
            }

            CapabilityTeam = newCapabilityTeam;

            // Value has changed, reset the value of Subordinate Group since it depends on this property.
            SetSubordinateGroup(null);
        }

        /// <summary>
        /// Sets the value of <see cref="SubordinateGroup"/>.
        /// </summary>
        /// <param name="newSubordinateGroup">The new value for <see cref="SubordinateGroup"/>.</param>
        /// <remarks>
        /// - Can be changed to null.
        /// - If set must be a child group of <see cref="CapabilityTeam"/>.
        /// - Used during header generation.
        /// </remarks>
        public void SetSubordinateGroup(Group newSubordinateGroup)
        {
            // If a value has been provided, ensure CapabilityTeam is not null.
            if (newSubordinateGroup != null && CapabilityTeam == null)
            {
                throw new MissingCapabilityTeamException();
            }

            // If a value has been provided, ensure it is a child of CapabilityTeam.
            if (newSubordinateGroup != null && CapabilityTeam.Children.Contains(newSubordinateGroup) == false)
            {
                throw new ParentGroupMismatchException(newSubordinateGroup, CapabilityTeam);
            }

            SubordinateGroup = newSubordinateGroup;
        }

        /// <summary>
        /// Sets the value of <see cref="MultiRefs"/>.
        /// </summary>
        /// <param name="multiRefs">The new value for <see cref="MultiRefs"/>.</param>
        /// <remarks>
        /// - Can be changed to null.
        /// - If set must be a child group of <see cref="CapabilityTeam"/>.
        /// - Used during header generation.
        /// </remarks>
        public void SetMultiRefs(ICollection<Group> multiRefs)
        {
            MultiRefs = multiRefs;
        }

        /// <summary>
        /// Gets the next <see cref="Ac322DocumentAttachment.Position"/> for a new reference being added to
        /// <see cref="References"/>.
        /// </summary>
        /// <returns>Number to use for a new <see cref="Ac322DocumentAttachment"/> within this document.</returns>
        public int GetNextReferencePosition()
        {
            var nextReferencePosition = StartingAttachmentPosition;

            if (References.Any())
            {
                nextReferencePosition = References.Max(ac322DocumentReference => ac322DocumentReference.Position) + 1;
            }

            return nextReferencePosition;
        }

        /// <summary>
        /// Gets the next <see cref="Ac322DocumentAttachment.Position"/> for a new annex being added to
        /// <see cref="Annexes"/>.
        /// </summary>
        /// <returns>Number to use for a new <see cref="Ac322DocumentAttachment"/> within this document.</returns>
        public int GetNextAnnexPosition()
        {
            var nextAnnexPosition = StartingAttachmentPosition;

            if (Annexes.Any())
            {
                nextAnnexPosition = Annexes.Max(ac322DocumentAnnex => ac322DocumentAnnex.Position) + 1;
            }

            return nextAnnexPosition;
        }

        /// <summary>
        /// Gets the next <see cref="Ac322DocumentAttachment.Position"/> for a new enclosure being added to
        /// <see cref="Enclosures"/>.
        /// </summary>
        /// <returns>Number to use for a new <see cref="Ac322DocumentAttachment"/> within this document.</returns>
        public int GetNextEnclosurePosition()
        {
            var nextEnclosurePosition = StartingAttachmentPosition;

            if (Enclosures.Any())
            {
                nextEnclosurePosition = Enclosures.Max(ac322DocumentEnclosure => ac322DocumentEnclosure.Position) + 1;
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

        /// <summary>
        /// Generates a formatted action officer.
        /// </summary>
        /// <param name="actionOfficer">Action officer to format.</param>
        /// <returns>Formatted action officer string.</returns>
        protected override string FormattedActionOfficer(User actionOfficer)
        {
            if (actionOfficer.SubStatus == SubStatuses.Military)
            {
                // Rank Initial. Surname, NATION-ABREV SERVICE-ABREV (ext last 4 of phone number)
                return string.Format(
                    "{0} {1}. {2}, {3} {4} (ext {5})",
                    actionOfficer.NatoRankTitle.Name,
                    actionOfficer.FirstName[0],
                    actionOfficer.LastName,
                    actionOfficer.Nationality.Abbreviation,
                    actionOfficer.MilitaryService.Abbreviation,
                    actionOfficer.Phone.Substring(Math.Max(0, actionOfficer.Phone.Length - 4)));
            }
            else
            {
                // Initial. Surname, NATION-ABREV CIV (ext last 4 of phone number)
                return string.Format(
                    "{0}. {1}, {2} CIV (ext {3})",
                    actionOfficer.FirstName[0],
                    actionOfficer.LastName,
                    actionOfficer.Nationality.Abbreviation,
                    actionOfficer.Phone.Substring(Math.Max(0, actionOfficer.Phone.Length - 4)));
            }
        }
    }
}
