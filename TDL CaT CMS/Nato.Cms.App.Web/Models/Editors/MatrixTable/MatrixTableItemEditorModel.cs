namespace Nato.Cms.App.Web.Models.Editors.MatrixTable
{
    /// <summary>
    /// Represents a single check box cell within a checkable matrix table.
    /// </summary>
    public class MatrixTableItemEditorModel
    {
        /// <summary>
        /// The ID of the column the check box belongs to.
        /// </summary>
        public int ColumnId { get; set; }

        /// <summary>
        /// The ID of the row the check box belongs to.
        /// </summary>
        public int RowId { get; set; }

        /// <summary>
        /// Whether or not the check box has been checked.
        /// </summary>
        public bool Checked { get; set; }

        /// <summary>
        /// Whether or not this check box is disabled and cannot be changed.
        /// </summary>
        public bool Disabled { get; set; }
    }
}
