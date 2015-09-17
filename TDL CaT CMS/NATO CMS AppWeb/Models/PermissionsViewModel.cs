using Nato.Cms.App.Web.Models.Editors.MatrixTable;

namespace Nato.Cms.App.Web.Models
{
    public class PermissionsViewModel
    {
        public MatrixTableEditorModel PermissionsMatrix { get; set; }

        /// <summary>
        /// Initialises the properties of the view model.
        /// </summary>
        public PermissionsViewModel()
        {
            PermissionsMatrix = new MatrixTableEditorModel();
        }
    }
}