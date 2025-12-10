using System.Collections.Generic;
using System.ComponentModel;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Model for the nav bar
    /// </summary>
    public class NhqReportsModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NhqReportsModel"/> class.
        /// </summary>
        public NhqReportsModel()
        {
            CurrentUserIsSuperUser = false;
            CurrentUserIsNatoHqStaff = false;
        }

        /// <summary>
        /// Gets or sets the selected Meeting Document type for the search view.
        /// </summary>
        [DisplayName("Groups")]
        public int? GroupId { get; set; }

        /// <summary>
        /// Gets or sets list of groups to shown in the group management menu drop down
        /// </summary>
        public IEnumerable<SelectListItem> Groups { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a super user or not. Used to show/hide Administration options
        /// </summary>
        public bool CurrentUserIsSuperUser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current user is a NATO HQ user or not. Used to show/hide My Documents drop down
        /// </summary>
        public bool CurrentUserIsNatoHqStaff { get; set; }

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
        /// Gets or sets a value indicating whether the user is a Group Manager.
        /// </summary>
        public bool CurrentUserIsGroupManager { get; set; }
    }
}
