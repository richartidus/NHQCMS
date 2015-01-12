using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    /// <summary>
    /// Additional operations a Releasability repository must support over the <see cref="IBasicRepository"/>
    /// </summary>
    public interface IReleasabilityRepository : IBasicRepository<Releasability, int> { }
}
