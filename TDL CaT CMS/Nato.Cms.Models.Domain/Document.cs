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
        /// Type of document 
        /// </summary>
        public virtual DocumentType DocumentType { get; set; }

        /// <summary>
        /// Source of the document
        /// </summary>
        public virtual DocumentOwner Source { get; set; }

        /// <summary>
        /// Private collection behind <see cref="Revisions"/>
        /// </summary>
        private readonly ICollection<Revision> m_revisions = new Collection<Revision>();

        /// <summary>
        /// Revisions for this document
        /// </summary>
        public virtual ICollection<Revision> Revisions
        {
            get
            { return m_revisions; }
        }
                    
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
      
        /// <summary>
        /// Returns the revisions of this document that are publicly available 
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Revision> GetPublishedRevisions()
        {
            return Revisions.Where(r => r.Status == RevisionStatus.Accepted);
        }

        /// <summary>
        /// The group the document was submitted to
        /// </summary>
        /// <returns></returns>
        public Group SubmittedTo()
        {
            return Revisions.FirstOrDefault().Meeting.Group;
        }

        /// <summary>
        /// Gets the specified revision
        /// </summary>
        /// <param name="revisionId">Id of the revision</param>
        /// <returns></returns>
        public Revision GetRevision(int revisionId)
        {
            var matchingRevision = Revisions.FirstOrDefault(r => r.Id == revisionId);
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
            return GetPublishedRevisions().FirstOrDefault(r => r.RevisionNumber == latestRevisionNumber);
        }



        /// <summary>
        /// EF Foreign key
        /// </summary>
        [ForeignKey("DocumentType")]
        public int DocumentTypeId { get; private set; }

        /// <summary>
        /// EF foreign key
        /// </summary>
        [ForeignKey("Source")]
        public int OriginatorId { get; private set; }

    }
}
