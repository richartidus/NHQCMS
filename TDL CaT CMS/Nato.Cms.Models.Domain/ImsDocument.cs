using System;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a document produced by the NATO Head quarters staff
    /// </summary>
    public class ImsDocument : Document
    {
        /// <summary>
        /// The permission required to view metadata of the document.
        /// </summary>
        public override Permission ViewPublishedMetadataPermission
        {
            get { throw new NotImplementedException(); }
        }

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
        /// Additional checks that a derived class would need to make
        /// </summary>
        /// <param name="meetingToBeRaisedAt">Meeting revision is being raised at</param>
        protected override void AdditionalNewRevisionChecks(Meeting meetingToBeRaisedAt)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Constructor for the document object
        /// </summary>
        protected ImsDocument()
        {
        }

        /// <summary>
        /// Constructor for mocking
        /// </summary>
        /// <param name="numberBase">Number base of the document</param>
        /// <param name="docOwner">The owner of the document </param>
        /// <param name="docType">The type of the document</param>
        /// <param name="id">Id of the document id</param>
        public ImsDocument(string numberBase, DocumentOwner docOwner, DocumentType docType, int id) : base(numberBase, docOwner, docType,id)
        {
            
        }
    }
}
