using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a specific revision of a document
    /// </summary>
    public class DocumentRevision:DataStoreEntityBase<DocumentRevision,Guid>
    {
        /// <summary>
        /// File for the revision
        /// </summary>
        private File m_file = default(File);
        
        /// <summary>
        /// Revision Number of the document
        /// </summary>
        public int RevisionNumber { get; set; }

        /// <summary>
        /// EF constructor
        /// </summary>
        protected DocumentRevision() { }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="file">Name of the file</param>
        /// <param name="id">Id of the revision in database</param>
        public DocumentRevision(File file, Guid id=default(Guid)):base(id)
        {
            m_file = file;
        }

    }
}
