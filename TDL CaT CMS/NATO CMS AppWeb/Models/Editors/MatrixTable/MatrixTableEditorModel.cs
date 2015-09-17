using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models.Editors.MatrixTable
{
    /// <summary>
    /// Editor model for checkable matrix tables.
    /// </summary>
    public class MatrixTableEditorModel
    {
        /// <summary>
        /// Defines the headers to use in the matrix table.
        /// </summary>
        public Dictionary<int, string> Headers { get; set; }

        /// <summary>
        /// The rows of the table. Each row also contains the columns for that row.
        /// </summary>
        public IEnumerable<MatrixTableRowEditorModel> Rows { get; set; }

        /// <summary>
        /// Initialise the model for matrix tables.
        /// </summary>
        public MatrixTableEditorModel()
        {
            Headers = new Dictionary<int, string>();
            Rows = new List<MatrixTableRowEditorModel>();
        }
    }
}
