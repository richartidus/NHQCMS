using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.ViewConfigurationFactories
{
    /// <summary>
    /// Contains information about how a view should be configured before returning to the user
    /// </summary>
    public class ViewConfiguration
    {
        /// <summary>
        /// Name of the view that should be used
        /// </summary>
        public string ViewName { get; set; }

        /// <summary>
        /// Model to be used with the view
        /// </summary>
        public object Model { get; set; }

        /// <summary>
        /// Permission that should be used for the permission
        /// </summary>
        public Permission Permission { get; set; }

    }
}