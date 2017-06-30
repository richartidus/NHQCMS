using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.Editors.MatrixTable;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Permissions
{
    /// <summary>
    /// View model used on account permissions matrix views.
    /// </summary>
    public class AccountPermissionsMatrixViewModel
    {
        /// <summary>
        /// ID given to the column which contains the check boxes on Account Permission matrix tables.
        /// </summary>
        private const int GRANTED_COLOUMN_ID = 0;

        /// <summary>
        /// Name given to the column which contains the check boxes on Account Permission matrix tables.
        /// </summary>
        private const string GRANTED_COLUMN_NAME = "Granted";

        /// <summary>
        /// Initializes a new instance of the <see cref="AccountPermissionsMatrixViewModel"/> class.
        /// </summary>
        public AccountPermissionsMatrixViewModel()
        {
            PermissionsMatrix = new MatrixTableEditorModel();

            PermissionsMatrix.Headers = new Dictionary<int, string>
            {
                { GRANTED_COLOUMN_ID, GRANTED_COLUMN_NAME }
            };
        }

        /// <summary>
        /// The database ID of the account the permissions are for.
        /// </summary>
        public int AccountId { get; set; }

        /// <summary>
        /// The permissions matrix editor.
        /// </summary>
        public MatrixTableEditorModel PermissionsMatrix { get; set; }

        /// <summary>
        /// The users full name. Used for displaying only.
        /// </summary>
        public string UserFullName { get; set; }

        /// <summary>
        /// The database ID of the group the account is for. Used for links only.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// The name of the group the account is for. Used for displaying only.
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// Name of the role the account has.
        /// </summary>
        public string InheritedRoleName { get; set; }

        /// <summary>
        /// Gets the selected matrix permissions.
        /// </summary>
        public IEnumerable<Permission> SelectedPermissions
        {
            get
            {
                return PermissionsMatrix.AllCheckedItems
                    .Select(item => item.RowId)
                    .Cast<Permission>();
            }
        }

        /// <summary>
        /// Whether or not to show the save successful alert message.
        /// </summary>
        public bool SaveSuccessful { get; set; }

        /// <summary>
        /// Checks the passed permissions in the matrix.
        /// </summary>
        /// <param name="permissionsToMark">List of permissions that need to be checked.</param>
        /// <param name="disableChanges">Prevents the checked permissions from being changed.</param>
        public void MarkPermissions(IEnumerable<Permission> permissionsToMark, bool disableChanges)
        {
            foreach (var permissionToMark in permissionsToMark)
            {
                var assoicatedMatrixItem = PermissionsMatrix.AllItems.FirstOrDefault(
                    item =>
                        item.RowId == (int)permissionToMark);
                if (assoicatedMatrixItem != null)
                {
                    assoicatedMatrixItem.Checked = true;
                    assoicatedMatrixItem.Disabled = disableChanges;
                }
            }
        }
    }
}
