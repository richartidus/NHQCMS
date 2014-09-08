using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Basic view model for the Group 
    /// </summary>
    public class GroupViewModel
    {
        /// <summary>
        /// Database Id for the Group
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the group
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Parent of the group
        /// </summary>
        public GroupViewModel Parent { get; set; }

        /// <summary>
        /// Children of the group
        /// </summary>
        public IEnumerable<GroupViewModel> Children { get; set; }
    }
}