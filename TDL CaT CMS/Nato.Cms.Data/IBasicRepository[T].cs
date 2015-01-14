using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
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
        /// Retrieve entities from data store based on supplied conditions
        /// </summary>
        /// <param name="filter">Linq expression to filter results by</param>
        /// <param name="orderBy">Expression to order list by</param>
        /// <param name="includeArchived">Whether to include archived or not</param>
        /// <returns>Entities matchgin criteria</returns>
        IEnumerable<TEntity> Get(
            Expression<Func<TEntity, bool>> filter,
            Func<IQueryable<TEntity>, IOrderedEnumerable<TEntity>> orderBy = null,
            bool includeArchived = false);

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
