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
        
        public string Name { get; set; }

        /// <summary>
        /// The nationality of the participant.
        /// </summary>
        public string Nationality { get; set; }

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

        public string Position { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }
    }
}