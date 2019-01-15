using System;
using System.Linq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interaction with <see cref="ArchivedUserDetails"/> entities.
    /// </summary>
    public class ArchivedUserDetailsService : BaseDbEntityService<ArchivedUserDetails>, IArchivedUserDetailsService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ArchivedUserDetailsService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        public ArchivedUserDetailsService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Method for storing the archived <see cref="User"/> details.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being archived.</param>
        public void StoreArchivedUserDetails(User user)
        {
            user.EnsureNotNull(nameof(user));
            EnsureNoDuplicate(user);
            Save(new ArchivedUserDetails(user));
        }

        /// <summary>
        /// Method for getting the <see cref="ArchivedUserDetails"/> entity for the given archived <see cref="User"/>.
        /// </summary>
        /// <param name="userId">The Id of the archived <see cref="User"/> to get the archived details for.</param>
        /// <returns>The <see cref="ArchivedUserDetails"/> entity for the given archived <see cref="User"/>.</returns>
        public ArchivedUserDetails GetForArchivedUser(int userId)
        {
            return GetAll()
                .SingleOrDefault(archive => archive.ArchivedUserEntity.Id == userId);
        }

        /// <summary>
        /// Method for ensuring that the <see cref="ArchivedUserDetails"/> entity doesn't already exist in the database.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being archived.</param>
        private void EnsureNoDuplicate(User user)
        {
            if (GetAll().Any(arch => arch.ArchivedUserEntity.Id == user.Id))
            {
                throw new InvalidOperationException("Archived user details already exist in database");
            }
        }
    }
}
