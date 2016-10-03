using System.Collections.Generic;
using System.ComponentModel;
using Nato.Cms.App.Web.Models.Documents;

namespace Nato.Cms.App.Web.Models
{
    public class DocumentViewModel
    {
        private IEnumerable<RevisionViewModel> m_revisions = new List<RevisionViewModel>();

        private string m_title = string.Empty;

        public int Id { get; set; }

        [DisplayName("Document Number")]
        public string DocumentNumber { get; set; }

        public string Title
        {
            get { return m_title; }
            set { m_title = value.Trim(); }
        }

        [DisplayName("Security Classification")]
        public string SecurityClassification { get; set; }

        public string Releasability { get; set; }

        /// <summary>
        /// The Id relating to the actual document in the Database.
        /// </summary>
        public int FileRevisionId { get; set; }

        /// <summary>
        /// The Name of the Document.
        /// </summary>
        public string FileRevisionTitle { get; set; }

        public bool IsGroupManager { get; set; }

        public bool IsFromOriginator { get; set; }

        /// <summary>
        /// Whether the current user is a collaborator on the document or not.
        /// </summary>
        public bool IsCollaborator { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user can edit the metadata.
        /// </summary>
        public bool CanEditMetaData { get; set; }

        /// <summary>
        /// Gets or sets the summary of the collaboration.
        /// </summary>
        public CollaborationSummaryViewModel CollaborationSummary { get; set; }

        public IEnumerable<RevisionViewModel> Revisions
        {
            get { return m_revisions; }
            set { m_revisions = value; }
        }

        /// <summary>
        /// The details of a draft document (or null if the document contains no draft copy).
        /// </summary>
        public DocumentsDraftViewModel Draft { get; set; }
    }
}
