using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// The document that the change proposal has been raised against.
    /// </summary>
    public class MovementRecordConfigurationItemViewModel
    {
        /// <summary>
        /// The order in which a configuration item appears in the agenda
        /// </summary>
        public int ConfigurationItemAgendaOrder { get; set; }

        /// <summary>
        /// The name of the standard that the change proposal is raised against.
        /// </summary>
        public string Name { get; set; }
    }
}