using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using System.Linq;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents Documents
    /// </summary>
    public abstract class Document : DataStoreEntityBase
    {
        /// <summary>
        /// Private collection behind <see cref="Revisions"/>
        /// </summary>
        private readonly ICollection<Revision> m_revisions = new Collection<Revision>();
               
        /// <summary>
        /// Source of the document
        /// </summary>
        public virtual DocumentOwner Originator { get; private set; }

        /// <summary>
        /// Title of the document
        /// </summary>
        public string Title { get; set; }
        
        /// <summary>
        /// Identifying number for the document 
        /// </summary>
        public abstract string DocumentNumber { get; }

        /// <summary>
        /// The base part of the document number that will not change
        /// </summary>
        public string DocumentNumberBase { get; private set; }
    
        /// <summary>
        /// Revisions for this document
        /// </summary>
        public virtual ICollection<Revision> Revisions
        {
            get
            { return m_revisions; }
        }

        /// <summary>
        /// The type of document
        /// </summary>
        public virtual DocumentType Type { get; private set; }

        /// <summary>
        /// EF constructor
        /// </summary>
        protected Document()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="originator">Originator of the document</param>
        /// <param name="type">Type of document</param>
        /// <param name="id">Id of the document</param>
        protected Document(string documentNumberBase ,DocumentOwner originator,DocumentType type, int id = default(int))
            : base(id)
        {
            Originator = originator;
            Type = type;
            DocumentNumberBase = documentNumberBase;
        }
      
        /// <summary>
        /// Returns the revisions of this document that are publicly available 
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Revision> GetPublishedRevisions()
        {
            return Revisions.Where(r => r.Status == RevisionStatus.Approved);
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
        /// Returns version of document
        /// </summary>
        /// <param name="revisionNumber"></param>
        /// <returns></returns>
        public Revision GetRevision(int revisionNumber)
        {
            return Revisions.FirstOrDefault(r => r.RevisionNumber == revisionNumber);
        }

        /// <summary>
        /// Used to find the latest version of a Document for displaying in the Reference view.
        /// </summary>
        /// <returns></returns>
        public Revision GetLatestRevision()
        {
            Revision latestRevision = default(Revision);
            var publishedRevisions = GetPublishedRevisions();

            if (publishedRevisions.Any())
            {
                var latestRevisionNumber = publishedRevisions.Max(r => r.RevisionNumber);
                latestRevision =publishedRevisions.FirstOrDefault(r => r.RevisionNumber == latestRevisionNumber);
            }
            return latestRevision;
        }

        protected bool HasDraft()
        {
            var drafts =
                Revisions.Count(r => r.Status == RevisionStatus.Draft || r.Status == RevisionStatus.ApprovalPending);
            return drafts > 0;
        }

    }
}
