using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.Editors.MatrixTable
{
    /// <summary>
    /// Represents a single row in a checkable matrix table.
    /// </summary>
    public class MatrixTableRowEditorModel
    {
        /// <summary>
        /// The label to show for the row.
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// The columns of the table for the current row.
        /// </summary>
        public List<MatrixTableItemEditorModel> Columns { get; set; }

        /// <summary>
        /// Initialise and create a model to represent a row in a matrix table.
        /// </summary>
        public MatrixTableRowEditorModel()
        {
            Columns = new List<MatrixTableItemEditorModel>();
        }
    }
}
