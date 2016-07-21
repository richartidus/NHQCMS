namespace Nato.Cms.App.Web.Models.Editors.ActioneeList
{
    /// <summary>
    /// View model for each list item in an <see cref="ActioneeListViewModel"/>.
    /// </summary>
    public class ActioneeListViewModelItem
    {
        /// <summary>
        /// Gets or sets the actual value for the list item.
        /// </summary>
        public int Value { get; set; }

        /// <summary>
        /// Gets or sets the label to display in the list item.
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether state of the checkbox for the list item.
        /// </summary>
        public bool Checked { get; set; }
    }
}