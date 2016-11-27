using System.Collections.Generic;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Groups.Participants
{
    /// <summary>
    /// The view model for the page for viewing all participants.
    /// </summary>
    public class ParticipantsViewModel
    {
        /// <summary>
        /// Gets or sets a value indicating whether the user can edit the roles for the authorised users.
        /// </summary>
        public bool CanEditRoles { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Group"/> the participants belong to.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the participants.
        /// </summary>
        public IEnumerable<ParticipantsUserViewModel> Users { get; set; }
    }
}