using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Additional operations a nation repository must support over the <see cref="IBasicRepository"/>
    /// </summary>
    public interface IMembershipRepository : IBasicRepository<Membership, int> { }
}
