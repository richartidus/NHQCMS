using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories.RepositoryInterfaces
{
    /// <summary>
    /// Additional operations a Releasability repository must support over the <see cref="IRepository{TEntity}"/>
    /// </summary>
    public interface IReleasabilityRepository : IRepository<Releasability> { }
}
