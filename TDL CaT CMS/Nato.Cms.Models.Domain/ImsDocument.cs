using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a document produced by the NATO Head quarters staff
    /// </summary>
    public class ImsDocument : Document
    {

        /// <summary>
        /// Whether French translation is required
        /// </summary>
        public bool FrenchTranslationRequired { get; set; }

        /// <summary>
        /// Remarks made by the originator
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// The Community that owns this document
        /// </summary>
        public virtual Community Owner { get; private set; }

        /// <summary>
        /// Substructure element (e.g. C3 Board or Capability Panel) the document is has been submitted to
        /// </summary>
        public virtual Group TargetSubstructure { get; private set; }

        /// <summary>
        /// User that creating the document
        /// </summary>
        public virtual User OriginatingUser { get; private set; }

        /// <summary>
        /// EF constructor
        /// </summary>
        protected ImsDocument()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="originatingUser">User that created the document</param>
        /// <param name="documentNumberBase">Immutable part of the document number</param>
        /// <param name="originator">Originator of the document</param>
        /// <param name="type">Type of document</param>
        /// <param name="id">Id of the document</param>
        /// <param name="owner">Community that owns this document</param>
        /// <param name="targetSubstructure">Group document is being submitted to</param>
        protected ImsDocument(Community owner, Group targetSubstructure, User originatingUser, string documentNumberBase, DocumentOwner originator, DocumentType type, int id = default(int))
            : base(documentNumberBase, originator, type, id)
        {
            Owner = owner;
            TargetSubstructure = targetSubstructure;
            OriginatingUser = originatingUser;
        }

        #region Permissions
        /// <summary>
        /// The permission required to view metadata of the document.
        /// </summary>
        public override Permission ViewPublishedMetadataPermission
        {
            get { throw new NotImplementedException(); }
        }

        /// <summary>
        /// Addressee of the document
        /// </summary>
        public string Addressee { get; set; }

        /// <summary>
        /// The permission required to create a new revision.
        /// </summary>
        public override Permission NewRevisionPermission
        {
            get { throw new NotImplementedException(); }
        }

        /// <summary>
        /// The permission required to check out/in a draft revision.
        /// </summary>
        public override Permission CheckOutInDraftPermission
        {
            get { throw new NotImplementedException(); }
        }

        /// <summary>
        /// The permission required to view draft documents.
        /// </summary>
        public override Permission ViewDraftPermission
        {
            get { throw new NotImplementedException(); }
        }

        /// <summary>
        /// The permission required to view published revisions.
        /// </summary>
        public override Permission ViewPublishedRevisionPermission
        {
            get { throw new NotImplementedException(); }
        }

        /// <summary>
        /// The permission required to request that a draft be published.
        /// </summary>
        public override Permission RequestPublishPermission
        {
            get { throw new NotImplementedException(); }
        }

        /// <summary>
        /// The permission required to publish or reject a draft revision.
        /// </summary>
        public override Permission PublishRejectPermission
        {
            get { throw new NotImplementedException(); }
        }

        #endregion

        /// <summary>
        /// Factory method that creates a new revision of the document
        /// </summary>
        /// <param name="meetingRaisedAt">Meeting the revision is being raised at</param>
        /// <param name="classification">Classification of the revision</param>
        /// <param name="releasability">Releasability of the revision</param>
        /// <returns>New revision</returns>
        public Revision NewRevision(Classification classification, Releasability releasability)
        {
            var newRevisionNumber = Revisions.Any() ? Revisions.Count() : 0;
            var newRevision = new Revision(newRevisionNumber, classification, releasability, this);
            Revisions.Add(newRevision);

            return newRevision;
        }

        /// <summary>
        /// Gets the document number for a given revision from the class inheriting this
        /// </summary>
        /// <param name="revisionNumber">Revision number to get revision for</param>
        /// <returns></returns>
        protected override string GetDocumentNumberForRevision(int revisionNumber)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Whether the user can edit the draft of this document
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public override bool UserCanWorkWithDrafts(User user)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Group document was submitted to
        /// </summary>
        /// <returns></returns>
        public override CapabilityTeam SubmittedTo()
        {
            throw new NotImplementedException();
            //return TargetSubstructure;
        }
    }
}
