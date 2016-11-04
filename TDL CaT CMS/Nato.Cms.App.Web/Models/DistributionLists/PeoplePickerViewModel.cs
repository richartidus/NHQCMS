using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.DistributionLists
{
    /// <summary>
    /// View model for the people picker editor.
    /// </summary>
    public class PeoplePickerViewModel
    {
        /// <summary>
        /// Gets or sets the users that have been selected on the people picker.
        /// </summary>
        public IEnumerable<PeoplePickerItemViewModel> SelectedUsers { get; set; }
            = new List<PeoplePickerItemViewModel>();
    }
}
