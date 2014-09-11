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
        /// <param name="connectionStringName">Name of the connection string in the config file</param>
        protected EntityFrameworkRepositoryBase(string connectionStringName)
            : base(connectionStringName)
        {
            m_entities = m_DbContext.Set<TEntity>();
        }

        /// <summary>
        /// Inserts the supplied entity into the database.
        /// </summary>
        /// <param name="entity">Entity to insert</param>
        public void Save(TEntity entity)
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
        /// Returns all entities of type from the database
        /// </summary>
        /// <returns></returns>
        public virtual IEnumerable<TEntity> Get()
        {
            return Entities.ToList();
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
    }
}
