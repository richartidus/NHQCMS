using System.Collections.Generic;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models.Nhqc3sGlobalRoles
{
    /// <summary>
    /// View model for managing global roles throughout the system
    /// </summary>
    public class Nhqc3sGlobalRoleManageViewModel
    {
        /// <summary>
        /// Gets or sets the database Id of the DirectorUserRoleId
        /// </summary>
        public int DirectorUserRoleId { get; set; }

        /// <summary>
        /// Gets or sets the database Id of the Director User
        /// </summary>
        public int? DirectorUserId { get; set; }

        /// <summary>
        /// Gets or sets the database Id of the DirectorUserRoleId
        /// </summary>
        public int DeputyDirectoryUserRoleId { get; set; }

        /// <summary>
        /// Gets or sets the Id of the Deputy Director
        /// </summary>
        public int? DeputyDirectorId { get; set; }

        /// <summary>
        /// Gets or sets the database Id of the DirectorUserRoleId
        /// </summary>
        public int ChairmanUserRoleId { get; set; }

        /// <summary>
        /// Gets or sets the User Id of the Chairman
        /// </summary>
        public int? ChairmanId { get; set; }

        /// <summary>
        /// Gets or sets the database Id of the DgimsUserRole
        /// </summary>
        public int DgimsUserRoleId { get; set; }

        /// <summary>
        /// Gets or sets the database Id of the Dgims user.
        /// </summary>
        public int? DgimsId { get; set; }

        /// <summary>
        /// Gets or sets the property used to correctly build drop down boxes, and represents the selected user
        /// </summary>
        public int? SelectedIHubUser { get; set; }

        /// <summary>
        /// Gets or sets the List of users who hold the IHubPublishing Role
        /// </summary>
        public IEnumerable<iHubPublishingUserViewModel> IHubUsers { get; set; }

        /// <summary>
        /// Gets or sets the list of available users for drop-downs. This is not stored in the actual model.
        /// </summary>
        public SelectList Users { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the save operation was a success
        /// </summary>
        public bool SaveSuccess { get; set; }
    }
}
