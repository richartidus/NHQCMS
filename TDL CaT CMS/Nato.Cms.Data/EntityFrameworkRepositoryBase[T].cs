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
    public abstract class EntityFrameworkRepositoryBase<TEntity>:EntityFrameworkRepositoryBase,IBasicRepository<TEntity> where TEntity:class ,IDataStoreEntity
    {      
        /// <summary>
        /// member variable for <see cref="Entities"/>
        /// </summary>
        private IDbSet<TEntity> m_entities;

        /// <summary>
        /// Entities in data store
        /// </summary>
        protected virtual IDbSet<TEntity>Entities
        {
            get
            {
                if (m_entities == null)
                    m_entities = m_DbContext.Set<TEntity>();
                return m_entities;
            }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="connectionStringName">Name of the connection string in the config file</param>
        protected EntityFrameworkRepositoryBase(string connectionStringName) : base(connectionStringName) { }
        
        /// <summary>
        /// Inserts the supplied entity into the database.
        /// </summary>
        /// <param name="entity">Entity to insert</param>
        public void Save(TEntity entity)
        {
            if (entity.IsFromDataStore())
            {
                throw new NotSupportedException("Currently cannot update an existing nation");
            }
            else
            {
                Insert(entity);
            }
        }

        /// <summary>
        /// Inserts the object into the database
        /// </summary>
        /// <param name="entity">Object to insert</param>
        private void Insert(TEntity entity)
        {       
            this.Entities.Add(entity);
            this.m_DbContext.SaveChanges();
        }



        /// <summary>
        /// Returns all entities of type from the database
        /// </summary>
        /// <returns></returns>
        public virtual IEnumerable<TEntity> Get()
        {
            return m_entities.ToList();
        }
    }
}
