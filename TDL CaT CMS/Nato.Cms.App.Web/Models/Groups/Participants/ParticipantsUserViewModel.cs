using System.ComponentModel;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Groups.Participants
{
    /// <summary>
    /// View model for a participant of a <see cref="Group"/>.
    /// </summary>
    public class ParticipantsUserViewModel
    {
        /// <summary>
        /// Gets or sets the ID of the participant in the User table.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the full name (including rank/title) of the user.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets or sets the nationality of the participant.
        /// </summary>
        public string Nation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating wether the participant is a Head of Delegation or not.
        /// </summary>
        [DisplayName("User Type")]
        public string GroupPosition { get; set; }

        /// <summary>
        /// Gets or sets the status the participant belongs to.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the organisation the participant belongs to.
        /// </summary>
        public string Organisation { get; set; }

        /// <summary>
        /// Gets or sets the users job/position within their organisation.
        /// </summary>
        public string Position { get; set; }

        /// <summary>
        /// Gets or sets the users email address.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the users phone number.
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Gets or sets the id of the account that associates the user with the group
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="PermissionRole"/> of the <see cref="Account"/>.
        /// </summary>
        [DisplayName("Permission")]
        public string PermissionRole { get; set; }
    }
}
