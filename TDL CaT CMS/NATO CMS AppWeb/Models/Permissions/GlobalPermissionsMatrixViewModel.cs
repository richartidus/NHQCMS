using Nato.Cms.App.Web.Models.Editors.MatrixTable;

namespace Nato.Cms.App.Web.Models.Permissions
{
    /// <summary>
    /// View model used on global permissions matrix views.
    /// </summary>
    public class GlobalPermissionsMatrixViewModel
    {
        /// <summary>
        /// The permissions matrix editor.
        /// </summary>
        public MatrixTableEditorModel PermissionsMatrix { get; set; }

        /// <summary>
        /// Initialises the properties of the view model.
        /// </summary>
        public GlobalPermissionsMatrixViewModel()
        {
            PermissionsMatrix = new MatrixTableEditorModel();
        }
    }
}