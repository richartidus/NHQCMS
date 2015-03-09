using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Linq;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents Documents
    /// </summary>
    public class Document : DataStoreEntityBase< int>
    {
        /// <summary>
        /// Type of the document
        /// </summary>
        [ForeignKey("DocumentType")]
        public int DocumentTypeId { get; private set; }


        [ForeignKey("Source")]
        public int OriginatorId { get; private set; }

        /// <summary>
        /// EF constructor
        /// </summary>
        protected Document() { }

        /// <summary>
        /// Constructor
        /// </summary>

        /// <param name="docTypeId"></param>
        /// <param name="id">Datastore id of the file</param>
        /// <param name="nationId"></param>
        public Document(int docTypeId, int nationId, int id = default(int))
            : base(id)
        {
            DocumentTypeId = docTypeId;
            OriginatorId = nationId;
        }

        public virtual DocumentType DocumentType { get; set; }

        public virtual DocumentOwner Source { get; set; }

        private ICollection<Revision> m_revisions = new Collection<Revision>();

        public virtual ICollection<Revision> Revisions
        {
            get
            { return m_revisions; }    
        }

        /// <summary>
        /// Returns the revisions of this document that are publicly available 
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Revision> GetPublishedRevisions()
        {
            return Revisions.Where(r => r.Status == RevisionStatus.Accepted);
        }

        public Group SubmittedTo()
        {
            return Revisions.FirstOrDefault().Meeting.Group;
        }


        public Revision GetRevision(int revisionId)
        {
            var matchingRevision = Revisions.Where(r => r.Id == revisionId).FirstOrDefault();
            if (matchingRevision == default(Revision))
            {
                throw new ArgumentException("No revision matching Id found");
            }
            return matchingRevision;
        }

        /// <summary>
        /// Used to find the latest version of a Document for displaying in the Reference view.
        /// </summary>
        /// <returns></returns>
        public Revision GetLatestRevision()
        {
            var latestRevisionNumber = GetPublishedRevisions().Max(r => r.RevisionNumber);
            return GetPublishedRevisions().Where(r => r.RevisionNumber == latestRevisionNumber).FirstOrDefault();
        }

    }
}
