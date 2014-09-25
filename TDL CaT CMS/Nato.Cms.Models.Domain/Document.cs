using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents a Document
    /// </summary>
    public class Document
    {

        /// <summary>
        /// Revisions for document
        /// </summary>
        private List<DocumentRevision> m_revisions = new List<DocumentRevision>();

        /// <summary>
        /// Name of the document
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// New revision of document
        /// </summary>
        /// <param name="newRevision">New revision of the document</param>
        public void NewRevision(DocumentRevision newRevision)
        {
            m_revisions.Add(newRevision);
        }

    }
}
