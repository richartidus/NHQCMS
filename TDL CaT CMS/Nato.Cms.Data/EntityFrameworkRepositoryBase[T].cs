using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data
{
    /// <summary>
    /// Generic base class for Entity framework repositories
    /// </summary>
    /// <typeparam name="TEntity">Type for Entity repository is for</typeparam>
    public abstract class EntityFrameworkRepositoryBase<TEntity, TId> : EntityFrameworkRepositoryBase, IBasicRepository<TEntity, TId> where TEntity : class ,IDataStoreEntity<TId>
    {
        /// <summary>
        /// member variable for <see cref="Entities"/>
        /// </summary>
        private IDbSet<TEntity> m_entities;

        /// <summary>
        /// Entities in data store
        /// </summary>
        protected virtual IDbSet<TEntity> Entities
        {
            get
            {
                return m_entities;
            }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext">Context this repository will use to access the database</param>
        protected EntityFrameworkRepositoryBase(CmsDbContext dbContext)
            : base(dbContext)
        {
            m_entities = m_DbContext.Set<TEntity>();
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
        /// Updates the entity in the database
        /// </summary>
        /// <param name="entityToUpdate">Entity to be updated</param>
        private void Update(TEntity entityToUpdate)
        {
            m_entities.Attach(entityToUpdate);
            var entry = m_DbContext.Entry(entityToUpdate);
            entry.State = EntityState.Modified;       
            this.m_DbContext.SaveChanges();

        }

        /// <summary>
        /// Inserts the object into the database
        /// </summary>
        /// <param name="newEntity">Object to insert</param>
        private void Insert(TEntity newEntity)
        {
            this.Entities.Add(newEntity);
            this.m_DbContext.SaveChanges();
        }

        /// <summary>
        /// Returns all entities of type from the database.
        /// </summary>
        /// <param name="includeArchive">Whether results should include archived entities.</param>
        /// <returns>IEnumerable of entities.</returns>
        public virtual IEnumerable<TEntity> Get(bool includeArchive = false)
        {
            IEnumerable<TEntity> results = Entities;
            if (!includeArchive)
            {
               results = results.Where(entity => entity.Archived == false);
            }
            return results.ToList();
        }

        /// <summary>
        /// Returns the entity that matches the supplied Id
        /// </summary>
        /// <param name="id">Id of the entity</param>
        /// <exception cref="EntityNotFoundException">Throw when an entity matching the Id is not found</exception>
        /// <returns>Retrieved entity</returns>
        public TEntity Get(TId id)
        {
            var entity = Entities.Find(id);

            if (entity == default(TEntity))
            {
                var errorMessage = string.Format("Entity of type {0} with id of {1} not found", typeof(TEntity), id);
                throw new EntityNotFoundException(errorMessage);
            }
            else
            {
                return entity;
            }
        }

        /// <summary>
        /// Deletes the entity that matches the supplied ID
        /// </summary>
        /// <param name="id">ID of the entity to delete</param>
        /// <exception cref="EntityNotFoundException">Throw when an entity matching the ID is not found</exception>
        public void Delete(TId id)
        {
            var entity = Entities.Find(id);

            if (entity == default(TEntity))
            {
                var errorMessage = string.Format("Entity of type {0} with id of {1} not found", typeof(TEntity), id);
                throw new EntityNotFoundException(errorMessage);
            }
            else
            {
                Entities.Remove(entity);
                m_DbContext.SaveChanges();
            }
        }

        public void Archive(TId id)
        {
            var entity = Entities.Find(id);

            if (entity == default(TEntity))
            {
                var errorMessage = string.Format("Entity of type {0} with id of {1} not found", typeof(TEntity), id);
                throw new EntityNotFoundException(errorMessage);
            }
            else
            {
                entity.Archived = true;

                var entry = m_DbContext.Entry(entity);
                entry.State = EntityState.Modified;

                m_DbContext.SaveChanges();
            }
        }

        /// <summary>
        /// Retrieve entities from data store based on supplied conditions
        /// </summary>
        /// <param name="filter">Linq expression to filter results by</param>
        /// <param name="orderBy">Expression to order list by</param>
        /// <param name="includeArchived">Whether to include archived or not</param>
        /// <returns>Entities matchgin criteria</returns>
        public IEnumerable<TEntity> Get(
            System.Linq.Expressions.Expression<Func<TEntity, bool>> filter, 
            Func<IQueryable<TEntity>, IOrderedEnumerable<TEntity>> orderBy = null,
            bool includeArchived = false)
        {

            IQueryable<TEntity> query = m_entities;
            query = query.Where(filter);

            if (!includeArchived)
            {
                query = query.Where(entity => entity.Archived == false);
            }
      
            if (orderBy != null)
            {
                return orderBy(query).ToList();
            }
            else
            {
                return query.ToList();
            }           
        }
    }
}
