using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    /// <summary>
    /// Additional operations a community repository must support over the <see cref="IBasicRepository"/>
    /// </summary>
    public interface ICommunityRepository : IBasicRepository<Community, int> { }
}
