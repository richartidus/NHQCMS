using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using LinqKit;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Repositories
{
    /// <summary>
    /// Generic base class for Entity framework repositories
    /// </summary>
    /// <typeparam name="TEntity">Type for Entity repository is for</typeparam>
    public class GenericRepository<TEntity> : IRepository<TEntity>
        where TEntity : DataStoreEntityBase
    {
        /// <summary>
        /// Context to the database
        /// </summary>
        protected readonly CmsDbContext context;

        /// <summary>
        /// member variable for <see cref="Entities"/>
        /// </summary>
        private readonly IDbSet<TEntity> entities;

        /// <summary>
        /// Whether object has been disposed
        /// </summary>
        private bool m_disposed = false;

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericRepository{TEntity}"/> class.
        /// </summary>
        /// <param name="dbContext">Context that this repository will use to access the database</param>
        public GenericRepository(CmsDbContext dbContext)
        {
            context = dbContext;
            entities = context.Set<TEntity>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GenericRepository{TEntity}"/> class.
        /// </summary>
        /// <remarks>For unit testing.</remarks>
        protected GenericRepository()
        {
        }

        /// <summary>
        /// Gets the underlying <see cref="IQueryable{TEntity}"/> that the repository uses.
        /// </summary>
        /// <param name="includeArchived">Whether to include archived entities or not.</param>
        /// <returns>The underlying <see cref="IQueryable{TEntity}"/> that the repository uses.</returns>
        public virtual IQueryable<TEntity> UnderlyingDbSet(bool includeArchived = false)
        {
            var underlyingDbSet = entities as IQueryable<TEntity>;

            // Filter out archived if not including them.
            if (includeArchived == false)
            {
                underlyingDbSet = underlyingDbSet.Where(entity => entity.Archived == false);
            }

            return underlyingDbSet;
        }

        /// <summary>
        /// Helper to load a collection property.
        /// </summary>
        /// <param name="entity">The entity to load.</param>
        /// <param name="navigationProperty">The collection property to load.</param>
        /// <typeparam name="TElement">The collection property type.</typeparam>
        public virtual void LoadCollection<TElement>(TEntity entity, Expression<Func<TEntity, ICollection<TElement>>> navigationProperty)
            where TElement : class
        {
            context.Entry(entity).Collection(navigationProperty).Load();
        }

        /// <summary>
        /// Returns the entity that matches the supplied Id
        /// </summary>
        /// <param name="id">Id of the entity</param>
        /// <exception cref="EntityNotFoundException">Throw when an entity matching the Id is not found</exception>
        /// <returns>Retrieved entity</returns>
        public virtual TEntity Get(int id)
        {
            var query = entities.AsQueryable();
            var entity = query.FirstOrDefault(e => e.Id == id);
            EnsureEntityRetrieved(id, entity);

            return entity;
        }

        /// <summary>
        /// Returns the entity that matches the supplied Id, including archived values depending on
        /// the boolean value provided.
        /// </summary>
        /// <param name="id">Id of the entity.</param>
        /// <param name="includeArchive">Whether results should include archived entities.</param>
        /// <exception cref="EntityNotFoundException">Throw when an entity matching the Id and archive value is not found.</exception>
        /// <returns>Retrieved entity.</returns>
        public virtual TEntity Get(int id, bool includeArchive = false)
        {
            var entity = Get(id);
            if (includeArchive == false && entity.Archived)
            {
                throw new EntityNotFoundException($"Unable to find an un-archived {nameof(TEntity)} with the ID {id}.");
            }

            return entity;
        }

        /// <summary>
        /// Returns all entities of type from the database.
        /// </summary>
        /// <param name="includeArchive">Whether results should include archived entities.</param>
        /// <returns>IEnumerable of entities.</returns>
        public virtual IEnumerable<TEntity> Get(bool includeArchive = false)
        {
            IEnumerable<TEntity> results = entities;
            if (!includeArchive)
            {
                results = results.Where(entity => entity.Archived == false);
            }

            return results.ToList();
        }

        /// <summary>
        /// Retrieve entities from data store based on supplied conditions
        /// </summary>
        /// <param name="filter">Linq expression to filter results by</param>
        /// <param name="includeArchived">Whether to include archived or not</param>
        /// <param name="noTracking">Whether retrieve objects should be tracked by the repository. True = read only</param>
        /// <returns>Entities matching criteria</returns>
        public virtual IEnumerable<TEntity> Get(
            Expression<Func<TEntity, bool>> filter,
            bool includeArchived = false,
            bool noTracking = false)
        {
            IQueryable<TEntity> query = entities.AsQueryable();
            query = query.AsExpandable().Where(filter);

            if (!includeArchived)
            {
                query = query.Where(entity => entity.Archived == false);
            }

            if (noTracking)
            {
                query.AsNoTracking();
            }

            return query.ToList();
        }

        /// <summary>
        /// Retrieve entities from data store based on supplied conditions
        /// </summary>
        /// <param name="filter">Linq expression to filter results by</param>
        /// <param name="includeProperties">Properties of the entity to eager load</param>
        /// <param name="includeArchived">Whether archived objects should also be returned</param>
        /// <param name="noTracking">Whether retrieve objects should be tracked by the repository. True = read only</param>
        /// <returns>Entities matching criteria</returns>
        public virtual IEnumerable<TEntity> Get(
            Expression<Func<TEntity, bool>> filter,
            string includeProperties,
            bool includeArchived = false,
            bool noTracking = false)
        {
            IQueryable<TEntity> query = entities.AsQueryable();

            foreach (var includeProperty in includeProperties.Split(
                new[] { ',' },
                StringSplitOptions.RemoveEmptyEntries))
            {
                query = query.Include(includeProperty);
            }

            query = query.AsExpandable().Where(filter);

            if (!includeArchived)
            {
                query = query.Where(entity => entity.Archived == false);
            }

            if (noTracking)
            {
                query.AsNoTracking();
            }

            return query.ToList();
        }

        /// <summary>
        /// Inserts the supplied entity into the database.
        /// </summary>
        /// <param name="entity">Entity to insert</param>
        public virtual void Save(TEntity entity)
        {
            if (entity.IsFromDataStore())
            {
                Update(entity);
            }
            else
            {
                Insert(entity);
            }
        }

        /// <summary>
        /// Deletes the entity that matches the supplied ID
        /// </summary>
        /// <param name="id">ID of the entity to delete</param>
        /// <exception cref="EntityNotFoundException">Throw when an entity matching the ID is not found</exception>
        public virtual void Delete(int id)
        {
            var entity = Get(id);
            entities.Remove(entity);
            context.SaveChanges();
        }

        /// <summary>
        /// Marks the object matching the id as archived
        /// </summary>
        /// <param name="id"></param>
        public virtual void Archive(int id)
        {
            var entity = Get(id);
            Archive(entity);
        }

        /// <summary>
        /// Begins a new transaction on the database and returns the transactions context.
        /// </summary>
        /// <returns>Context for working with the transaction.</returns>
        public virtual ITransaction BeginTransaction()
        {
            return new EntityFrameworkTransaction(context.Database.BeginTransaction());
        }

        /// <summary>
        /// Disposes of repository
        /// </summary>
        public virtual void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Archives the supplied entity
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="archive">True to archive the entity, false to unarchive.</param>
        public virtual void Archive(TEntity entity, bool archive = true)
        {
            entity.Archived = archive;
            Save(entity);
        }

        /// <summary>
        /// Carries our disposal of this object
        /// </summary>
        /// <param name="disposing">True when use called</param>
        protected virtual void Dispose(bool disposing)
        {
            if (!m_disposed)
            {
                if (disposing)
                {
                    // managed resources
                    // TODO: review the disposal of this context.  This context is passed to the repository and so shouldn't being disposing by it. Check there is no negative consequences to removing the call
                    context.Dispose();
                }

                // unmanaged resources
            }

            m_disposed = true;
        }

        /// <summary>
        /// Ensures an entity has been retrieved from the database
        /// </summary>
        /// <param name="id"></param>
        /// <param name="entity"></param>
        private void EnsureEntityRetrieved(int id, TEntity entity)
        {
            if (entity == default(TEntity))
            {
                var errorMessage = string.Format("Entity of type {0} with id of {1} not found", typeof(TEntity), id);
                throw new EntityNotFoundException(errorMessage);
            }
        }

        /// <summary>
        /// Updates the entity in the database
        /// </summary>
        /// <param name="entityToUpdate">Entity to be updated</param>
        private void Update(TEntity entityToUpdate)
        {
            entities.Attach(entityToUpdate);
            var entry = context.Entry(entityToUpdate);
            entry.State = EntityState.Modified;
            context.SaveChanges();
        }

        /// <summary>
        /// Inserts the object into the database
        /// </summary>
        /// <param name="newEntity">Object to insert</param>
        private void Insert(TEntity newEntity)
        {
            entities.Add(newEntity);
            context.SaveChanges();
        }
    }
}
