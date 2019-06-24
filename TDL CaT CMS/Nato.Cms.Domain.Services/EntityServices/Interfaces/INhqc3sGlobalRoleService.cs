using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    /// <summary>
    /// Interface for <see cref="Nhqc3sGlobalRoleService"/>.
    /// </summary>
    public interface INhqc3sGlobalRoleService : IBaseDbEntityService<Nhqc3sGlobalRole>
    {
        /// <summary>
        /// Assigns the given <see cref="User"/> to the given <see cref="GlobalRole"/>
        /// </summary>
        /// <param name="user">The <see cref="User"/> to assign to the <see cref="Nhqc3sGlobalRole"/>.</param>
        /// <param name="role">The role to assign the user to.</param>
        /// <param name="newIHubPublisher">Optional bool to set if the role being assigned is iHub publishing, true if the user is a new iHub publisher, false if the user is replacing the iHub publisher (In cases of where there is only 1 iHub publisher)</param>
        void AssignNewGlobalRole(User user, GlobalRole role, bool newIHubPublisher = true);
    }
}
