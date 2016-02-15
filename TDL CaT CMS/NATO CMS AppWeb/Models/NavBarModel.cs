using System.Collections.Generic;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Model for the nav bar
    /// </summary>
    public class NavBarModel
    {
        /// <summary>
        /// Constructors
        /// </summary>
        public NavBarModel()
        {
            Groups = new List<NavBarGroupModel>();
            UnreadNotifications = new List<Notification>();
            CurrentUserIsSuperUser = false;
            CurrentUserIsNatoHqStaff = false;
        }

        /// <summary>
        /// List of groups to shown in the group management menu drop down
        /// </summary>
        public IEnumerable<NavBarGroupModel> Groups { get; set; }

        /// <summary>
        /// List of unread notifications for the current user
        /// </summary>
        public IEnumerable<Notification> UnreadNotifications { get; set; }

        /// <summary>
        /// Whether the current user is a super user or not. Used to show/hide Administration options
        /// </summary>
        public bool CurrentUserIsSuperUser { get; set; }

        /// <summary>
        /// Whether the current user is a NATO HQ user or not. Used to show/hide My Documents drop down
        /// </summary>
        public bool CurrentUserIsNatoHqStaff { get; set; }

        /// <summary>
        /// The ID of the current user in the CMS database.
        /// </summary>
        public int CurrentUserId { get; set; }
    }

    /// <summary>
    /// Model for the nav bar 
    /// </summary>
    public class NavBarGroupModel
    {
        public int Id { get; set; }

        public string Name { get; set; }
    }
}
