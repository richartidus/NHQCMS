using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Editors.Collaborators
{
    /// <summary>
    /// Contains information of a <see cref="Collaborator"/> for use in views.
    /// </summary>
    public class CollaboratorListViewModelItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CollaboratorListViewModelItem"/> class.
        /// </summary>
        /// <remarks>Required by MVC for model binding.</remarks>
        public CollaboratorListViewModelItem()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CollaboratorListViewModelItem"/> class.
        /// </summary>
        /// <param name="user">The user to take data from.</param>
        /// <param name="collaborationRight">The access rights to the <see cref="Collaborations"/></param>
        public CollaboratorListViewModelItem(User user, CollaborationRight collaborationRight)
        {
            if (user == null)
            {
                throw new ArgumentNullException(nameof(user), "User cannot be null.");
            }
            else if (user != null)
            {
                UserId = user.Id;
                DisplayName = user.DisplayName;
                CollaborationRight = CollaborationRight;
                Status = user.GetUserStatus();
            }
        }

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> collaborating.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the Name to display for the <see cref="Collaborator"/>.
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// Gets or sets the Access rights for the collaborator.
        /// </summary>
        [Display(Name = "Read/Write")]
        public CollaborationRight CollaborationRight { get; set; }

        /// <summary>
        /// Gets or sets the Status of a <see cref="Collaborator"/>.
        /// </summary>
        public string Status { get; set; }
    }
}
