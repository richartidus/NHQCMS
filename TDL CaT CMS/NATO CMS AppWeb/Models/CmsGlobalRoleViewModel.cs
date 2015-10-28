using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Models.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Model representing a Cms Global Role view model
    /// </summary>
    public class CmsGlobalRoleViewModel
    {
        /// <summary>
        /// Id of the global role
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// The global role that has been applied
        /// </summary>
        public CmsGlobalRole Role { get; set; }
        
        /// <summary>
        /// The user(s) associated with the role. Depending on the AllowMultipleUsers flag, multiple users 
        /// may or may not be allowed.
        /// </summary>
        public List<UserViewModel> Users{ get; set; }
        
        /// <summary>
        /// Boolean value indicating whether multiple users can be associated with this role
        /// </summary>
        public bool AllowMultipeUsers
        {
            get
            {
                return CmsGlobalRoleHelper.IsAllowedMultipleUsers(Role);
            }
            set
            {
                AllowMultipeUsers = value;
            }
        }

        /// <summary>
        /// Constructor for the view model
        /// </summary>
        /// <param name="role">Role that the view model will store</param>
        /// <param name="user">Users that the view model will store</param>
        /// <param name="id">Id of the role that the view model will store</param>
        public CmsGlobalRoleViewModel(CmsGlobalRole role, List<UserViewModel> users, int id = 0)
        {
            Id = id;
            Role = role;
            Users = users;
        }
    }
}