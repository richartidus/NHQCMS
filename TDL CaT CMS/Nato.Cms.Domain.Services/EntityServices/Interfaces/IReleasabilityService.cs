using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    /// <summary>
    /// Interface for services that interact with <see cref="Releasability"/> entities.
    /// </summary>
    public interface IReleasabilityService : IBaseDbEntityService<Releasability>
    {
        /// <summary>
        /// Gets all selectable releasabilities.
        /// </summary>
        /// <returns>List of releasabilities that should be used in views.</returns>
        IQueryable<Releasability> GetSelectableReleasabilities();

        /// <summary>
        /// Method for getting the 'None' <see cref="Releasability"/>.
        /// </summary>
        /// <returns>The 'None' <see cref="Releasability"/>.</returns>
        Releasability GetNoneReleasability();
    }
}