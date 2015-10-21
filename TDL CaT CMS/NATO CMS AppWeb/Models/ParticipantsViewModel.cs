using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for the group participants list.
    /// </summary>
    public class ParticipantsViewModel
    {
        /// <summary>
        /// The ID of the participant in the User table.
        /// </summary>
        public int UserId { get; set; }
        
        /// <summary>
        /// The full name (including rank/title) of the user.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// The nationality of the participant.
        /// </summary>
        public string Nation { get; set; }

        /// <summary>
        /// Whether the participant is a Head of Delegation or not.
        /// </summary>
        [DisplayName("Group Position")]
        public string GroupPosition { get; set; }

        /// <summary>
        /// The status the participant belongs to.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// The organisation the participant belongs to.
        /// </summary>
        public string Organisation { get; set; }

        /// <summary>
        /// The users job/position within their organisation.
        /// </summary>
        public string Position { get; set; }

        /// <summary>
        /// The users email address.
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// The users phone number.
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// The id of the account that associates the user with the group
        /// </summary>
        public int AccountId { get; set; }
    }
}