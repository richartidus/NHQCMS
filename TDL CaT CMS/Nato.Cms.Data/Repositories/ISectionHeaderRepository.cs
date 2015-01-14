using Nato.Cms.Models.Domain;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Interface for accessing members of Section Headers from within the Controllers.
    /// </summary>
    public interface ISectionHeaderRepository : IBasicRepository<SectionHeader, int> { }
}
