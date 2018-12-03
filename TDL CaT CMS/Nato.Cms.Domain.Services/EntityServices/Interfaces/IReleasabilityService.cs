using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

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
        /// Method for removing a community from the 'None' releasability.
        /// </summary>
        /// <param name="community">The community to remove.</param>
        void UpdateNoneReleasabilityArchivedCommunity(Community community);

        /// <summary>
        /// Method for updating the None releasability for when a nation gets archived.
        /// </summary>
        /// <param name="nation">The nation to remove from the releasability.</param>
        void UpdateNoneReleasabilityArchivedNation(Nation nation);

        /// <summary>
        /// Method for getting the 'None' <see cref="Releasability"/>.
        /// </summary>
        /// <returns>The 'None' <see cref="Releasability"/>.</returns>
        Releasability GetNoneReleasability();

        /// <summary>
        /// Method for adding a <see cref="Nation"/> to the None <see cref="Releasability"/>.
        /// </summary>
        /// <param name="nation">The <see cref="Nation"/> to add to the None <see cref="Releasability"/>.</param>
        void UpdateNoneReleasabilityNewNation(Nation nation);

        /// <summary>
        /// Mehtod for adding a new <see cref="Community"/> to the None <see cref="Releasability"/>.
        /// </summary>
        /// <param name="community">The <see cref="Community"/> to add to the <see cref="Releasability"/>.</param>
        void UpdateNoneReleasabilityNewCommunity(Community community);
    }
}