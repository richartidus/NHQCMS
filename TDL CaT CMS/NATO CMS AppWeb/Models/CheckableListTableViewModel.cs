namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Represents a checkable item in a CheckableListTable EditorFor view
    /// </summary>
    public class CheckableListTableViewModel
    {
        /// <summary>
        /// Id number to use as the checkbox value
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Text to show next to the checkbox
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// Whether the checkbox is checked or not
        /// </summary>
        public bool Checked { get; set; }
    }
}