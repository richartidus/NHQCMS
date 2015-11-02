using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Class representing a single user who holds the iHubPublishing role
    /// </summary>
    public class iHubPublishingUserViewModel
    {
        /// <summary>
        /// Id of the role within the database
        /// </summary>
        public int iHubPublishingId { get; set; }

        /// <summary>
        /// Id of the user
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Full name of the user
        /// </summary>
        public string UserName { get; set; }
    }
}