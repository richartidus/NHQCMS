using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Data;
using Nato.Cms.Data.Migrations;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories
{
    /// <summary>
    /// Unit of work
    /// </summary>
    public class UnitOfWork : IDisposable
    {
        private readonly CmsDbContext context;

        /// <summary>
        /// For unit test mocking
        /// </summary>
        protected UnitOfWork() { }
        
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext"></param>
        public UnitOfWork(CmsDbContext dbContext)
        {
            context = dbContext;
        }

        /// <summary>
        /// Returns a repository to work with 
        /// </summary>
        /// <typeparam name="TEntity">Entity repository is for</typeparam>
        /// <returns>Repository for use with this entity</returns>
        public virtual GenericRepository<TEntity> GetRepository<TEntity>() where TEntity:DataStoreEntityBase
        {
            return new GenericRepository<TEntity>(context);
        }

        /// <summary>
        /// Save changes
        /// </summary>
        public void Save()
        {
            context.SaveChanges();
        }


        private bool disposed = false;

        
        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    context.Dispose();
                }
            }
            disposed = true;
        }

        /// <summary>
        /// Dispose of the repository
        /// </summary>
        /// <remarks>Disposing of Unit of work will render created repositories useless</remarks>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
