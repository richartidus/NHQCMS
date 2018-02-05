using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extensions for the releasability repository.
    /// </summary>
    public static class ReleasabilityRepository
    {
        /// <summary>
        /// Gets all displayable releasabilities for use in drop-downs.
        /// </summary>
        /// <param name="repository">The releasability repository being extended.</param>
        /// <returns>List of releasabilities that should be used in views.</returns>
        public static IEnumerable<Releasability> GetDisplayableReleasabilities(
            this GenericRepository<Releasability> repository)
        {
            return repository.Get(releasability => !releasability.OriginatorsChoice);
        }
    }
}
