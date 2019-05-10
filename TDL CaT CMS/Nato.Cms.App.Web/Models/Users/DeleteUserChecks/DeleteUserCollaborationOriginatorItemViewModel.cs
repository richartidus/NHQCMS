using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Common.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for viewing a single <see cref="DocumentCollaboration"/> that the <see cref="User"/> being deleted is <see cref="DocumentCollaboration.OriginatorUser"/>.
    /// </summary>
    public class DeleteUserCollaborationOriginatorItemViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserCollaborationOriginatorItemViewModel"/> class.
        /// </summary>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> to initialize the <see cref="DeleteUserCollaborationOriginatorItemViewModel"/> with.</param>
        public DeleteUserCollaborationOriginatorItemViewModel(DocumentCollaboration collaboration)
        {
            collaboration.EnsureNotNull(nameof(collaboration));
            CollaborationId = collaboration.Id;
            DocumentNumber = collaboration.Revision.DocumentNumber;
            TargetedEndDate = collaboration.TargetEndDate;
            Status = EnumHelper.GetValueDisplayName<DocumentCollaborationStatus>(collaboration.Status);
            UserId = collaboration.OriginatorUser.Id;
            DocumentId = collaboration.Revision.Document.Id;
        }

        /// <summary>
        /// Gets the Id of the <see cref="DocumentCollaboration"/>.
        /// </summary>
        [Required]
        public int? CollaborationId { get; private set; }

        /// <summary>
        /// Gets the <see cref="Document.DocumentNumber"/>.
        /// </summary>
        public string DocumentNumber { get; private set; }

        /// <summary>
        /// Gets the <see cref="DocumentCollaboration.TargetEndDate"/>.
        /// </summary>
        public DateTime TargetedEndDate { get; private set; }

        /// <summary>
        /// Gets the <see cref="DocumentCollaboration.Status"/>.
        /// </summary>
        public string Status { get; private set; }

        /// <summary>
        /// Gets the Id of the <see cref="Document"/>.
        /// </summary>
        public int DocumentId { get; private set; }

        /// <summary>
        /// Gets the Id of the <see cref="User"/> being deleted.
        /// </summary>
        [Required]
        public int? UserId { get; private set; }
    }
}