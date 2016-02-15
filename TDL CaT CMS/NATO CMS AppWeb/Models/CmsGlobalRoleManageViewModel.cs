using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for managing global roles throughout the system
    /// </summary>
    public class CmsGlobalRoleManageViewModel
    {
        /// <summary>
        /// Database Id of the DirectorUserRoleId
        /// </summary>
        public int DirectorUserRoleId { get; set; }

        /// <summary>
        /// Id of the Director User 
        /// </summary>
        public int? DirectorUserId { get; set; }

        /// <summary>
        /// Database Id of the DirectorUserRoleId
        /// </summary>
        public int DeputyDirectoryUserRoleId { get; set; }

        /// <summary>
        /// Id of the Deputy Director
        /// </summary>
        public int? DeputyDirectorId { get; set; }

        /// <summary>
        /// Database Id of the DirectorUserRoleId
        /// </summary>
        public int ChairmanUserRoleId { get; set; }
        /// <summary>
        /// User Id of the Chairman
        /// </summary>
        public int? ChairmanId { get; set; }

        /// <summary>
        /// Property used to correctly build drop down boxes, and represents the selected user
        /// </summary>
        public int? SelectedIHubUser { get; set; }

        /// <summary>
        /// List of users who hold the IHubPublishing Role
        /// </summary>
        public IEnumerable<iHubPublishingUserViewModel> IHubUsers { get; set; }

        /// <summary>
        /// List of available users for drop-downs. This is not stored in the actual model.
        /// </summary>
        public SelectList Users { get; set; }

        /// <summary>
        /// Indicates whether the save operation was a success
        /// </summary>
        public bool SaveSuccess { get; set; }

    }
}