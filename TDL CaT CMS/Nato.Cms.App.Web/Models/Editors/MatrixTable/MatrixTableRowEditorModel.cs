using System.Collections.Generic;
using System.Linq;

namespace Nato.Cms.App.Web.Models.Editors.MatrixTable
{
    /// <summary>
    /// Represents a single row in a checkable matrix table.
    /// </summary>
    public class MatrixTableRowEditorModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MatrixTableRowEditorModel"/> class.
        /// </summary>
        public MatrixTableRowEditorModel()
        {
            Columns = new List<MatrixTableItemEditorModel>();
        }

        /// <summary>
        /// The label to show for the row.
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// The columns of the table for the current row.
        /// </summary>
        public List<MatrixTableItemEditorModel> Columns { get; set; }

        /// <summary>
        /// Gets columns that are checked for the current row.
        /// </summary>
        public IEnumerable<MatrixTableItemEditorModel> CheckedColumns
        {
            get { return Columns.Where(column => column.Checked); }
        }
    }
}
