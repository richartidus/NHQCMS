using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Model used in view for removing a participant from a group
    /// </summary>
    public class RemoveParticipantViewModel
    {
        /// <summary>
        /// Id of the account associating a user with the group
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// Name to display for the user in confirmation modal
        /// </summary>
        public string UserDisplayName { get; set; }
    
    }
}