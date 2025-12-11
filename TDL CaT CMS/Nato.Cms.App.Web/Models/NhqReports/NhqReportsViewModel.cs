using System.Collections.Generic;
using System.ComponentModel;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models.NhqReports
{
    /// <summary>
    /// Model for the nav bar
    /// </summary>
    public class NhqReportsViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NhqReportsViewModel"/> class.
        /// </summary>
        public NhqReportsViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the selected Group Id for the search view.
        /// </summary>
        [DisplayName("Groups")]
        public int? GroupId { get; set; }

        /// <summary>
        /// Gets or sets list of groups to shown in the reports search criteria drop down
        /// </summary>
        public IEnumerable<SelectListItem> Groups { get; set; }
    }
}
