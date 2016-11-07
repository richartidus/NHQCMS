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

        /// <summary>
        /// Gets or sets the absolute URL to action to get auto-complete suggestions.
        /// </summary>
        public string AutoCompleteAction { get; set; }

        /// <summary>
        /// Gets or sets the absolute URL to action to get new row when a person is added.
        /// </summary>
        public string NewRowAction { get; set; }
    }
}
