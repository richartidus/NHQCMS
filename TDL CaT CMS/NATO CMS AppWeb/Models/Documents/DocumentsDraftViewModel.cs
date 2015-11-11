using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Models.Documents.Enums;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// View model used for display draft details for a document.
    /// </summary>
    public class DocumentsDraftViewModel
    {
        /// <summary>
        /// ID of the document the draft is within.
        /// </summary>
        public int DocumentId { get; set; }

        /// <summary>
        /// Whether the draft has an electronic copy stored within SharePoint.
        /// Used to show an alert informing users to check in an initial draft if one doesn't exist.
        /// </summary>
        public bool SharePointFileExists { get; set; }

        /// <summary>
        /// The type of checkout the draft file has.
        /// </summary>
        public CheckOutType CheckOutType { get; set; }

        /// <summary>
        /// The CMS ID of the user the file is checked out to.
        /// </summary>
        public int CheckedOutToCmsId { get; set; }

        /// <summary>
        /// The full name of the user the file is checked out to.
        /// </summary>
        public string CheckedOutTo { get; set; }

        /// <summary>
        /// The status of the draft revision.
        /// </summary>
        public RevisionStatus RevisionStatus { get; set; }

        /// <summary>
        /// Flag as to whether user is allowed to start collaboration on a document
        /// </summary>
        public bool UserCanStartCollaborationOnDocument { get; set; }

        /// <summary>
        /// Flag as to whether user is allowed to start collaboration on a document
        /// </summary>
        public bool UserHasPermissionToStartOrCancelCollaborationOnDocument { get; set; }

        /// <summary>
        /// Whether the current user can publish the document
        /// </summary>
        public bool UserCanPublishDocument { get; set; }

        public ICollection<CollaboratorViewModel> Collaborators { get; set; }

        /// <summary>
        /// Enum of flags to work out which draft buttons to display.
        /// </summary>
        public DocumentDraftButtons DraftButtons { get; set; }

        /// <summary>
        /// Date the collaboration is set to end
        /// </summary>
        public DateTime CollaborationTargetEndDate { get; set; }
    
        /// <summary>
        /// Constructor
        /// </summary>
        public DocumentsDraftViewModel()
        {
            Collaborators = new List<CollaboratorViewModel>();
        }
    }
}