using Nato.Cms.Models.Domain;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model used for users that are requesting access.
    /// </summary>
    public class RequestAccessViewModel : UserViewModel
    {
        /// <summary>
        /// The ID of the group the user is requesting an account in.
        /// </summary>
        [DisplayName("Group")]
        public int? GroupId { get; set; }

        /// <summary>
        /// The role the user has requested in the group.
        /// </summary>
        [DisplayName("User Type")]
        public Account.Roles? UserType { get; set; }

        [DisplayName("I do not have a NATO / National Communications Network number.")]
        public bool NsnDsnOptOut { get; set; }

        /// <summary>
        /// List of groups for group dropdown.
        /// </summary>
        public SelectList Groups { get; set; }

        /// <summary>
        /// List of user types that the user can request to be in the group.
        /// </summary>
        public SelectList UserTypes { get; set; }
    }
}