using System.Collections.Generic;
using System.Linq;

namespace Nato.Cms.App.Web.Models.Editors.MatrixTable
{
    /// <summary>
    /// Editor model for checkable matrix tables.
    /// </summary>
    public class MatrixTableEditorModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MatrixTableEditorModel"/> class.
        /// </summary>
        public MatrixTableEditorModel()
        {
            Headers = new Dictionary<int, string>();
            Rows = new List<MatrixTableRowEditorModel>();
        }

        /// <summary>
        /// Defines the headers to use in the matrix table.
        /// </summary>
        public Dictionary<int, string> Headers { get; set; }

        /// <summary>
        /// The rows of the table. Each row also contains the columns for that row.
        /// </summary>
        public IEnumerable<MatrixTableRowEditorModel> Rows { get; set; }

        /// <summary>
        /// Returns all checked items in the matrix table.
        /// </summary>
        public IEnumerable<MatrixTableItemEditorModel> AllCheckedItems
        {
            get { return Rows.SelectMany(row => row.CheckedColumns); }
        }

        /// <summary>
        /// Returns all items within a matrix table.
        /// </summary>
        public IEnumerable<MatrixTableItemEditorModel> AllItems
        {
            get { return Rows.SelectMany(row => row.Columns); }
        }
    }
}
