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
    public class Document : DataStoreEntityBase<Document, int>
    {
        /// <summary>
        /// Type of the document
        /// </summary>
        [ForeignKey("DocType")]
        public int DocTypeId { get; private set; }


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
            DocTypeId = docTypeId;
            OriginatorId = nationId;
        }

        public virtual DocumentType DocType { get; set; }

        public virtual ParticipatingEntity Source { get; set; }

        private ICollection<FileRevision> m_revisions = new Collection<FileRevision>();

        public virtual ICollection<FileRevision> Revisions
        {
            get
            { return m_revisions; }    
        }

        /// <summary>
        /// Returns the revisions of this document that are publicly available 
        /// </summary>
        /// <returns></returns>
        public IEnumerable<FileRevision> GetPublishedRevisions()
        {
            return Revisions.Where(r => r.Status == FileStatus.Accepted);
        }

        public Group SubmittedTo()
        {
            return Revisions.FirstOrDefault().Meeting.Group;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="revisionId"></param>
        /// <returns></returns>
        public FileRevision GetRevision(int revisionId)
        {
            var matchingRevision = Revisions.Where(r => r.Id == revisionId).FirstOrDefault();

            if (matchingRevision == default(FileRevision))
            {
                throw new ArgumentException("No revision matching Id found");
            }
            return matchingRevision;
        }

        /// <summary>
        /// Used to find the latest version of a Document for displaying in the Reference view.
        /// </summary>
        /// <returns></returns>
        public FileRevision GetLatestRevision()
        {
            var latestRevisionNumber = GetPublishedRevisions().Max(r => r.RevisionNumber);
            return GetPublishedRevisions().Where(r => r.RevisionNumber == latestRevisionNumber).FirstOrDefault();
        }

    }
}
