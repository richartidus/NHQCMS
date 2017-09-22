using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories
{
    /// <summary>
    /// Generic Interface for basic repository
    /// </summary>
    public interface IRepository<TEntity> : IDisposable
        where TEntity : IDataStoreEntity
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
        void Delete(int id);

        /// <summary>
        /// Gets the underlying <see cref="IQueryable{TEntity}"/> that the repository uses.
        /// </summary>
        /// <param name="includeArchived">Whether to include archived entities or not.</param>
        /// <returns>The underlying <see cref="IQueryable{TEntity}"/> that the repository uses.</returns>
        IQueryable<TEntity> UnderlyingDbSet(bool includeArchived = false);

        /// <summary>
        /// Helper to load a collection property.
        /// </summary>
        /// <param name="entity">The entity to load.</param>
        /// <param name="navigationProperty">The collection property to load.</param>
        /// <typeparam name="TElement">The collection property type.</typeparam>
        void LoadCollection<TElement>(TEntity entity, Expression<Func<TEntity, ICollection<TElement>>> navigationProperty) where TElement : class;

        /// <summary>
        /// Returns all entities in the data store
        /// </summary>
        /// <returns>List of entities</returns>
        IEnumerable<TEntity> Get(bool includeArchived = false);

        /// <summary>
        /// Retrieve entities from data store based on supplied conditions
        /// </summary>
        /// <param name="filter">Linq expression to filter results by</param>
        /// <param name="noTracking">Whether the repository should track the changes being made to the retrieved objects</param>
        /// <param name="includeArchived">Whether to include archived or not</param>
        /// <returns>Entities matching criteria</returns>
        IEnumerable<TEntity> Get(
            Expression<Func<TEntity, bool>> filter,
            bool includeArchived = false,
            bool noTracking = false);

        /// <summary>
        /// Retrieve entities from data store based on supplied conditions
        /// </summary>
        /// <param name="filter">Linq expression to filter results by</param>
        /// <param name="includeProperties">Properties of the entity to eager load</param>
        /// <param name="noTracking">Whether </param>
        /// <param name="includeArchived">Included archived objects of this type</param>
        /// <returns>Entities matching criteria</returns>
        IEnumerable<TEntity> Get(
            Expression<Func<TEntity, bool>> filter,
            string includeProperties,
            bool noTracking = false,
            bool includeArchived = false);

        /// <summary>
        /// Returns the entity that matches the supplied Id
        /// </summary>
        /// <param name="id">Id of the entity</param>
        /// <exception cref="EntityNotFoundException">Throw when an entity matching the Id is not found</exception>
        /// <returns>Retrieved entity</returns>
        TEntity Get(int id);

        /// <summary>
        /// Returns the entity that matches the supplied Id, including archived values depending on
        /// the boolean value provided.
        /// </summary>
        /// <param name="id">Id of the entity.</param>
        /// <param name="includeArchive">Whether results should include archived entities.</param>
        /// <returns>Retrieved entity.</returns>
        TEntity Get(int id, bool includeArchive = false);

        /// <summary>
        /// Archives the object
        /// </summary>
        /// <param name="id"></param>
        void Archive(int id);

        /// <summary>
        /// Begin a transaction
        /// </summary>
        /// <returns></returns>
        ITransaction BeginTransaction();
    }
}
