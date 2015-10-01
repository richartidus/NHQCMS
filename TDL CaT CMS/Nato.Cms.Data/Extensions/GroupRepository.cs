using System.Linq;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extension methods for the Group repository.
    /// </summary>
    public static class GroupRepository
    {
        /// <summary>
        /// Gets the TDL CaT group from the database.
        /// </summary>
        /// <param name="repository">The Group repository the extension method applies to.</param>
        /// <returns>TDL CaT group.</returns>
        public static Group GetTdlCat(this GenericRepository<Group> repository)
        {
            const string TDL_CAT_NAME = "TDL CaT";
            return repository.Get(group => group.Name == TDL_CAT_NAME).First();
        }
    }
}
