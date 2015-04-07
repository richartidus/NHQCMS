using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Responsible for passing the Head of Delegation (HoD) Id and Meeting Id to the <see cref="ActionItemStatusController"/>.
    /// </summary>
    public class ActionItemStatusViewModel
    {
        /// <summary>
        /// The Action Item Status is shown per meeting, though Action Items from previous meetings will show if they are still open.
        /// By narrowing down to a given meeting, the status of the Action Items can be preserved meeting to meeting.
        /// </summary>
        [Required]
        public int MeetingId { get; set; }

        /// <summary>
        /// Each head of delegation will be responsible for responding to an Action Item, thus it is required that they present themselves as such to the system.
        /// </summary>
        [Required]
        public int HeadOfDelegationId { get; set; }
    }
}