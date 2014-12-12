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
        /// The last name of the participant.
        /// </summary>
        [DisplayName("Last Name")]
        public string LastName { get; set; }

        /// <summary>
        /// The first name of the participant.
        /// </summary>
        [DisplayName("First Name")]
        public string FirstName { get; set; }

        /// <summary>
        /// The nationality of the participant.
        /// </summary>
        public string Nationality { get; set; }

        /// <summary>
        /// Whether the participant is a Head of Delegation or not.
        /// </summary>
        public bool IsHeadOfDelegation { get; set; }

        /// <summary>
        /// Whether the participant is a Manager or not.
        /// </summary>
        public bool IsManager { get; set; }

        /// <summary>
        /// The status the participant belongs to.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// The sub status the participant belongs to (if any).
        /// </summary>
        public string SubStatus { get; set; }

        /// <summary>
        /// The organisation the participant belongs to.
        /// </summary>
        public string Organisation { get; set; }
    }
}