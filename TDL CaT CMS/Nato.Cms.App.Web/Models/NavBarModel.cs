using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Model for the nav bar
    /// </summary>
    public class NavBarModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NavBarModel"/> class.
        /// </summary>
        public NavBarModel()
        {
            Groups = new List<NavBarGroupModel>();
            CurrentUserIsSuperUser = false;
			CurrentUserIsNatoHqStaff = false;
            CurrentUserIsHoD = false;
		}

		/// <summary>
		/// Gets or sets list of groups to shown in the group management menu drop down
		/// </summary>
		public IEnumerable<NavBarGroupModel> Groups { get; set; }

        /// <summary>
        /// Gets or sets the view model for unread notifications for the current user
        /// </summary>
        public NavBarNotificationsViewModel UnreadNotifications { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a super user or not. Used to show/hide Administration options
        /// </summary>
        public bool CurrentUserIsSuperUser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a NATO HQ user or not. Used to show/hide My Documents drop down
        /// </summary>
        public bool CurrentUserIsNatoHqStaff { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a HoD or not. Used to show/hide Administration options
        /// </summary>
        public bool CurrentUserIsHoD { get; set; }

        /// <summary>
        /// Gets or sets a value the ID of the current user in the CMS database.
        /// </summary>
        public int CurrentUserId { get; set; }

        /// <summary>
        /// Gets a value indicating whether the current user is either a super user or Nato hq staff
        /// </summary>
        public bool CurrentUserIsSuperUserOrNatoHqStaff
        {
            get
            {
                return CurrentUserIsSuperUser == true || CurrentUserIsNatoHqStaff == true;
            }
        }
        /// <summary>
        /// Gets a value indicating whether the current user is either a super user or Nato hq staff or was a HoD
        /// </summary>
        public bool CurrentUserIsSuperUserOrNatoHqStaffOrHoD
        {
            get
            {
                return CurrentUserIsSuperUser == true || CurrentUserIsNatoHqStaff == true || CurrentUserIsHoD == true;
            }
        }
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
