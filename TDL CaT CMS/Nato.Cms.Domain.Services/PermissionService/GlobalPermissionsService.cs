using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.PermissionService
{
    /// <summary>
    /// Service for working with global permissions.
    /// </summary>
    public class GlobalPermissionsService
    {
        /// <summary>
        /// Repository to use when working with global permissions.
        /// </summary>
        private readonly GenericRepository<GlobalPermission> m_globalPermissionRepository;

        /// <summary>
        /// Creates a new instance of the Global Permissions Service.
        /// </summary>
        /// <param name="globalPermissionRepository"></param>
        public GlobalPermissionsService(GenericRepository<GlobalPermission> globalPermissionRepository)
        {
            m_globalPermissionRepository = globalPermissionRepository;
        }

        /// <summary>
        /// Removes existing global permissions and replaces them with new permissions.
        /// </summary>
        /// <param name="newPermissions">The new global permissions to store.</param>
        /// <remarks>Uses transactions, will roll back if exceptions occur.</remarks>
        public void ReplaceGlobalPermissions(IEnumerable<GlobalPermission> newPermissions)
        {
            using (var transaction = m_globalPermissionRepository.BeginTransaction())
            {
                try
                {
                    DeleteExistingGlobalPermissions();

                    foreach (var newPermission in newPermissions)
                    {
                        m_globalPermissionRepository.Save(newPermission);
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Deletes all current Global Permissions.
        /// </summary>
        private void DeleteExistingGlobalPermissions()
        {
            foreach (var existingPermissionId in m_globalPermissionRepository.Get().Select(permission => permission.Id))
            {
                m_globalPermissionRepository.Delete(existingPermissionId);
            }
        }
    }
}
