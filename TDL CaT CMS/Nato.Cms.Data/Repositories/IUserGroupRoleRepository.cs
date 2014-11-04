using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Additional functionality that repository must implement over a <see cref="IBasicRepository"/>
    /// </summary>
    public interface IUserGroupRoleRepository : IBasicRepository<UserGroupRole, int> { }
}
