using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Model for the nav bar
    /// </summary>
    public class NavBarModel
    {
        /// <summary>
        /// List of groups to shown in the group management menu drop down
        /// </summary>
        public IEnumerable<NavBarGroupModel> Groups { get; set; }

        /// <summary>
        /// Constructors
        /// </summary>
        public NavBarModel()
        {
            Groups = new List<NavBarGroupModel>();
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