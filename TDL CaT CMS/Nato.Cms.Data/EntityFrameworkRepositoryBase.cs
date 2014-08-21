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
    /// Base class logic for Entity framework implementations of the <see cref="IBasicRepository"/> interface 
    /// </summary>
    /// <typeparam name="TEntity">Type for Entity repository is for</typeparam>
    /// <typeparam name="TIdentity">Type for the identifier for the entity</typeparam>
    public abstract class EntityFrameworkRepository<TEntity,TIdentity>:IBasicRepository<TEntity,TIdentity> where TEntity:class ,IDataStoreEntity<TIdentity>
    {
        /// <summary>
        /// Whether object has been disposed
        /// </summary>
        private bool m_disposed = false;

        /// <summary>
        /// member variable for <see cref="Entities"/>
        /// </summary>
        private IDbSet<TEntity> m_entities;

        /// <summary>
        /// Context to the database
        /// </summary>
        private DbContext m_context;

        /// <summary>
        /// Entities in data store
        /// </summary>
        protected virtual IDbSet<TEntity>Entities
        {
            get
            {
                if (m_entities == null)
                    m_entities = m_context.Set<TEntity>();
                return m_entities;
            }
        }
        
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="context">Context repository is to use</param>
        public EntityFrameworkRepository(CmsDbContext context)
        {
            m_context = context;
        }
        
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
            this.m_context.SaveChanges();
        }
        
        /// <summary>
        /// Disposes of repository
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Carries our disposal of this object
        /// </summary>
        /// <param name="disposing">True when use called</param>
        protected virtual void Dispose(bool disposing)
        {
            if(!this.m_disposed)
            {
                if(disposing)
                {
                    //managed resources
                }
                //unmanaged resources
            }
            m_disposed = true;
        }

        
       
    }
}
