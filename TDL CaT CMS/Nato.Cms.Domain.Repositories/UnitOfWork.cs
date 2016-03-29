using System;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories
{
    /// <summary>
    /// Unit of work
    /// </summary>
    public class UnitOfWork : IDisposable
    {
        private readonly CmsDbContext context;

        private bool disposed = false;

        /// <summary>
        /// For unit test mocking
        /// </summary>
        protected UnitOfWork()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dbContext"></param>
        public UnitOfWork(CmsDbContext dbContext)
        {
            context = dbContext;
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

        /// <summary>
        /// Returns a repository to work with
        /// </summary>
        /// <typeparam name="TEntity">Entity repository is for</typeparam>
        /// <returns>Repository for use with this entity</returns>
        public virtual GenericRepository<TEntity> GetRepository<TEntity>()
            where TEntity : DataStoreEntityBase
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
    }
}
