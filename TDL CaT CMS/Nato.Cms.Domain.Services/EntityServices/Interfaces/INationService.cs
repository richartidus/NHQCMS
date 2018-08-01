using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    /// <summary>
    /// Interface for services that interact with <see cref="Nation"/> entities.
    /// </summary>
    public interface INationService : IBaseDbEntityService<Nation>
    {
        /// <summary>
        /// Updates a <see cref="DocumentOwner"/>, with associated SharePoint site.
        /// </summary>
        /// <param name="documentOwner">The <see cref="DocumentOwner"/> to update.</param>
        /// <param name="currentName">The current name of <see cref="DocumentOwner"/>.</param>
        void Update(Nation documentOwner, string currentName);

        /// <summary>
        /// Create a new <see cref="DocumentOwner"/>, with associated SharePoint site.
        /// </summary>
        /// <param name="documentOwner">The <see cref="DocumentOwner"/> to save.</param>
        void Create(Nation documentOwner);

        /// <summary>
        /// Archives a <see cref="Nation"/>.
        /// </summary>
        /// <param name="nation">The <see cref="Nation"/> to archive.</param>
        void ArchiveNation(Nation nation);
    }
}