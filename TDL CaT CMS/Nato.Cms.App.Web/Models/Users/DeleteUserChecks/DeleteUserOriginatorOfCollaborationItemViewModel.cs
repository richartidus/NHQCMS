using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for viewing a single <see cref="DocumentCollaboration"/> that the <see cref="User"/> being deleted is <see cref="DocumentCollaboration.OriginatorUser"/>.
    /// </summary>
    public class DeleteUserOriginatorOfCollaborationItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserOriginatorOfCollaborationItemViewModel"/> class.
        /// </summary>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> to initialize the view model with.</param>
        public DeleteUserOriginatorOfCollaborationItemViewModel(DocumentCollaboration collaboration)
        {
            collaboration.EnsureNotNull(nameof(collaboration));
            CollaborationId = collaboration.Id;
            DocumentName = collaboration.Revision.DocumentName;
            DocumentNumber = collaboration.Revision.DocumentNumber;
            TargetedEndDate = collaboration.TargetEndDate;
            Status = collaboration.Status;
            UserId = collaboration.OriginatorUser.Id;
            DocumentId = collaboration.Revision.Document.Id;
        }

        /// <summary>
        /// Gets the Id of the <see cref="DocumentCollaboration"/>.
        /// </summary>
        [Required]
        public int? CollaborationId { get; private set; }

        /// <summary>
        /// Gets the document number for the <see cref="DocumentCollaboration"/>.
        /// </summary>
        public string DocumentNumber { get; private set; }

        /// <summary>
        /// Gets the document name for the <see cref="DocumentCollaboration"/>.
        /// </summary>
        public string DocumentName { get; private set; }

        /// <summary>
        /// Gets the targeted end date for the <see cref="DocumentCollaboration"/>.
        /// </summary>
        public DateTime TargetedEndDate { get; private set; }

        /// <summary>
        /// Gets the current status of the <see cref="DocumentCollaboration"/>.
        /// </summary>
        public DocumentCollaborationStatus Status { get; private set; }

        /// <summary>
        /// Gets the DocumentId for the <see cref="DocumentCollaboration"/>.
        /// </summary>
        public int DocumentId { get; private set; }

        /// <summary>
        /// Gets the userId of the <see cref="User"/> being deleted.
        /// </summary>
        [Required]
        public int? UserId { get; private set; }
    }
}