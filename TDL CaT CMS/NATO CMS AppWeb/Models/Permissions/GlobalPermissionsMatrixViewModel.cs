using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.Editors.MatrixTable;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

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
        /// Gets selected matrix permissions as GlobalPermission domain objects.
        /// </summary>
        public IEnumerable<GlobalPermission> SelectedGlobalPermissions
        {
            get
            {
                return PermissionsMatrix.AllCheckedItems
                    .Select(item => new GlobalPermission((Account.Roles)item.ColumnId, (Permission)item.RowId));
            }
        }

        /// <summary>
        /// Initialises the properties of the view model.
        /// </summary>
        public GlobalPermissionsMatrixViewModel()
        {
            PermissionsMatrix = new MatrixTableEditorModel();
        }
    }
}