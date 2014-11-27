using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data
{
    /// <summary>
    /// Generic Interface for basic repository
    /// </summary>
    public interface IBasicRepository<TEntity,TId> : IBasicRepository where TEntity : IDataStoreEntity<TId>
    {
        /// <summary>
        /// Inserts the entity into the repository
        /// </summary>
        /// <param name="entity">Entity to insert</param>
        void Save(TEntity entity);

        /// <summary>
        /// Deletes the entity from the repository
        /// </summary>
        /// <param name="id">ID of entity to delete</param>
        void Delete(TId id);

        /// <summary>
        /// Returns all entities in the data store
        /// </summary>
        /// <returns>List of entities</returns>
        IEnumerable<TEntity> Get(bool includeArchived = false);

        /// <summary>
        /// Returns the entity that matches the supplied Id
        /// </summary>
        /// <param name="id">Id of the entity</param>
        /// <exception cref="EntityNotFoundException">Throw when an entity matching the Id is not found</exception>
        /// <returns>Retrieved entity</returns>
        TEntity Get(TId id);

        void Archive(TId id);
    }
}
