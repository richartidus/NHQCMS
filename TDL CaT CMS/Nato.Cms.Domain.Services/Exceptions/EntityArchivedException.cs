using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.Exceptions
{
    /// <summary>
    /// Thrown when attempting to retrieve an archived entity when an un-archived entity is expected.
    /// </summary>
    public class EntityArchivedException : EntityNotFoundException
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EntityArchivedException"/> class.
        /// </summary>
        /// <param name="archivedEntity">Archived entity that is causing the exception.</param>
        public EntityArchivedException(DataStoreEntityBase archivedEntity)
            : base($"Unable to find an un-archived {archivedEntity.GetType().Name} with the ID {archivedEntity.Id}.")
        {
            ArchivedEntity = archivedEntity;
        }

        /// <summary>
        /// Gets the archived <see cref="DataStoreEntityBase"/> that caused the exception.
        /// </summary>
        public DataStoreEntityBase ArchivedEntity { get; private set; }
    }
}
