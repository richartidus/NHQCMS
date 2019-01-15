using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="ArchivedUserDetailsService"/>.
    /// </summary>
    public interface IArchivedUserDetailsService : IBaseDbEntityService<ArchivedUserDetails>
    {
        /// <summary>
        /// Method for storing the archived <see cref="User"/> details.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being archived.</param>
        void StoreArchivedUserDetails(User user);

        /// <summary>
        /// Method for getting the <see cref="ArchivedUserDetails"/> entity for the given archived <see cref="User"/>.
        /// </summary>
        /// <param name="userId">The Id of the archived <see cref="User"/> to get the archived details for.</param>
        /// <returns>The <see cref="ArchivedUserDetails"/> entity for the given archived <see cref="User"/>.</returns>
        ArchivedUserDetails GetForArchivedUser(int userId);
    }
}
