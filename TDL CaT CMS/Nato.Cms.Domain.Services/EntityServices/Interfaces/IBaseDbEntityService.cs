using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{
    /// <summary>
    /// Interface that base services for interacting with data store objects must implement.
    /// </summary>
    /// <typeparam name="TEntity">Type of entity the service works with.</typeparam>
    public interface IBaseDbEntityService<TEntity>
        where TEntity : IDataStoreEntity
    {
        /// <summary>
        /// Retrieve an entity, dependent on whether it is archived or not.
        /// </summary>
        /// <param name="id">Id of the entity to retrieve.</param>
        /// <param name="includeArchived">Boolean value indicating whether the entity can be archived or not.</param>
        /// <returns>Entity retrieved from the database.</returns>
        TEntity Get(int id, bool includeArchived = false);

        /// <summary>
        /// Returns all entities of type from the database.
        /// </summary>
        /// <returns>IEnumerable of entities.</returns>
        IEnumerable<TEntity> Get();

        /// <summary>
        /// Gets a queryable of all entities.
        /// </summary>
        /// <param name="includeArchived">Whether to include archived entities.</param>
        /// <returns>Queryable of all items in repository.</returns>
        IQueryable<TEntity> GetAll(bool includeArchived = false);

        /// <summary>
        /// Get all entities that are set to archived.
        /// </summary>
        /// <returns>All archived entities.</returns>
        IEnumerable<TEntity> GetArchivedEntities();

        /// <summary>
        /// Saves change to a new or modified entity.
        /// </summary>
        /// <param name="entityToSave">Entity to save.</param>
        void Save(TEntity entityToSave);

        /// <summary>
        /// Archives the supplied entity.
        /// </summary>
        /// <param name="entityToArchive">The entity to archive.</param>
        /// <param name="archive">True to archive, false to unarchive.</param>
        void Archive(TEntity entityToArchive, bool archive = true);
    }
}