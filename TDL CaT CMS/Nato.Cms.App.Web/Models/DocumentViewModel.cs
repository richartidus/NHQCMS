using System.Collections.Generic;
using System.ComponentModel;
using Nato.Cms.App.Web.Models.Collaborations;
using Nato.Cms.App.Web.Models.Documents;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model representing a <see cref="Document"/>.
    /// </summary>
    public class DocumentViewModel
    {
        /// <summary>
        /// Backing store for the <see cref="Title"/> property.
        /// </summary>
        private string _title = string.Empty;

        /// <summary>
        /// Gets or sets the Id of the <see cref="Document"/>.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the document number.
        /// </summary>
        [DisplayName("Document Number")]
        public string DocumentNumber { get; set; }

        /// <summary>
        /// Gets or sets the title of the <see cref="Document"/>.
        /// </summary>
        public string Title
        {
            get { return _title; }
            set { _title = value.Trim(); }
        }

        /// <summary>
        /// Gets or sets the name of the security classification.
        /// </summary>
        [DisplayName("Security Classification")]
        public string SecurityClassification { get; set; }

        /// <summary>
        /// Gets or sets the name of the <see cref="Releasability"/> for the <see cref="Document"/>.
        /// </summary>
        public string Releasability { get; set; }

        /// <summary>
        /// Gets or sets the Id relating to the actual document in the Database.
        /// </summary>
        public int FileRevisionId { get; set; }

        /// <summary>
        /// Gets or sets the name of the Document.
        /// </summary>
        public string FileRevisionTitle { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a <see cref="PermissionRole.GroupManager"/>
        /// </summary>
        public bool IsGroupManager { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="Document"/> was created from the current user.
        /// </summary>
        public bool IsFromOriginator { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a collaborator on the document or not.
        /// </summary>
        public bool IsCollaborator { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user can edit the metadata.
        /// </summary>
        public bool CanEditMetaData { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user can edit the draft.
        /// </summary>
        public bool CanEditDraft { get; set; }

        /// <summary>
        /// Gets or sets the summary of the collaboration.
        /// </summary>
        public CollaborationSummaryViewModel CollaborationSummary { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Collaborations.CollaborationHistoryViewModel"/>.
        /// </summary>
        public CollaborationHistoryViewModel CollaborationHistoryViewModel { get; set; }

        /// <summary>
        /// Gets or sets the view models for a <see cref="Revision"/>, that is associated with the <see cref="Document"/>.
        /// </summary>
        public IEnumerable<RevisionViewModel> Revisions { get; set; } = new List<RevisionViewModel>();

        /// <summary>
        /// Gets or sets the details of a draft document (or null if the document contains no draft copy).
        /// </summary>
        public DocumentsDraftViewModel Draft { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current <see cref="User"/> can view the collaboration history.
        /// </summary>
        public bool CanViewCollaborationHistory { get; set; }
    }
}
