using System;
using System.Collections.Generic;
using Nato.Cms.App.Web.Models.Documents.Enums;
using Nato.Cms.App.Web.Models.Editors.Collaborators;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// View model used for display draft details for a document.
    /// </summary>
    public class DocumentsDraftViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentsDraftViewModel"/> class.
        /// </summary>
        public DocumentsDraftViewModel()
        {
            Collaborators = new List<CollaboratorListViewModelItem>();
        }

        /// <summary>
        /// Gets or sets the ID of the document the draft is within.
        /// </summary>
        public int DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the ID of the draft <see cref="Revision"/>.
        /// </summary>
        public int RevisionId { get; set; }

        /// <summary>
        /// Gets or sets the document number for the draft <see cref="Revision"/>.
        /// </summary>
        public string DocumentNumber { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the draft has an electronic copy stored within SharePoint.
        /// Used to show an alert informing users to check in an initial draft if one doesn't exist.
        /// </summary>
        public bool SharePointFileExists { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the draft is checked out.
        /// </summary>
        public bool CheckedOut { get; set; }

        /// <summary>
        /// Gets or sets the CMS ID of the <see cref="User"/> the <see cref="File"/> is checked out to.
        /// </summary>
        public int CheckedOutToCmsId { get; set; }

        /// <summary>
        /// Gets or sets the full name of the <see cref="User"/> the <see cref="File"/> is checked out to.
        /// </summary>
        public string CheckedOutTo { get; set; }

        /// <summary>
        /// Gets or sets the status of the draft <see cref="Revision"/>.
        /// </summary>
        public RevisionStatus RevisionStatus { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="User"/> is allowed to start <see cref="DocumentCollaboration"/>
        /// on a <see cref="Document"/>.
        /// </summary>
        public bool UserCanStartCollaborationOnDocument { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="User"/> is allowed to start <see cref="DocumentCollaboration"/>
        /// on a <see cref="Document"/>.
        /// </summary>
        public bool UserHasPermissionToStartOrCancelCollaborationOnDocument { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current <see cref="User"/> can publish the document.
        /// </summary>
        public bool UserCanPublishDocument { get; set; }

        /// <summary>
        /// Gets or sets a list of <see cref="Collaborator"/> for the document.
        /// </summary>
        public ICollection<CollaboratorListViewModelItem> Collaborators { get; set; }

        /// <summary>
        /// Gets or sets an enum of flags to work out which draft buttons to display.
        /// </summary>
        public DocumentDraftButtons DraftButtons { get; set; }

        /// <summary>
        /// Gets or sets the date the <see cref="DocumentCollaboration"/> is set to end.
        /// </summary>
        public DateTime CollaborationTargetEndDate { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="DocumentCollaboration"/>.
        /// </summary>
        public int CollaborationId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the user can publish the document.
        /// </summary>
        public bool CanPublish { get; set; }
    }
}
