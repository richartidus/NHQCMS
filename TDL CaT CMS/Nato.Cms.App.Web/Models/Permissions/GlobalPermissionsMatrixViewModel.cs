using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.Editors.MatrixTable;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Permissions
{
    /// <summary>
    /// View model used on global permissions matrix views.
    /// </summary>
    public class GlobalPermissionsMatrixViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GlobalPermissionsMatrixViewModel"/> class.
        /// </summary>
        public GlobalPermissionsMatrixViewModel()
        {
            PermissionsMatrix = new MatrixTableEditorModel();
        }

        /// <summary>
        /// Gets or sets the permissions matrix editor.
        /// </summary>
        public MatrixTableEditorModel PermissionsMatrix { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the current <see cref="User"/> is a super user.
        /// </summary>
        public bool IsSuperUser { get; set; }

        /// <summary>
        /// Gets selected matrix permissions as GlobalPermission domain objects.
        /// </summary>
        public IEnumerable<GlobalPermission> SelectedGlobalPermissions
        {
            get
            {
                return PermissionsMatrix.AllCheckedItems
                    .Select(item => new GlobalPermission((PermissionRole)item.ColumnId, (Permission)item.RowId)).Where(item => item.Role != PermissionRole.Administrator);
            }
        }
    }
}
