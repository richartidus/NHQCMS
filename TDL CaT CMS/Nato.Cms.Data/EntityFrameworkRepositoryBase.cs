using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data
{
    /// <summary>
    /// Contains non generic elements common to all EntityFrameworkRepositories
    /// </summary>
    public abstract class EntityFrameworkRepositoryBase:IBasicRepository
    {
        
        /// <summary>
        /// Context to the database
        /// </summary>
        protected CmsDbContext m_DbContext
        {
            get;
            set;
        }

        /// <summary>
        /// Context to be used by the repository
        /// </summary>
        /// <param name="dbContext">Context that this repository will use to access the database</param>
        protected EntityFrameworkRepositoryBase(CmsDbContext dbContext)
        {
            this.m_DbContext = dbContext;
        }

        /// <summary>
        /// Begins a new transaction on the database and returns the transactions context.
        /// </summary>
        /// <returns>Context for working with the transaction.</returns>
        public ITransaction BeginTransaction()
        {
            return new EntityFrameworkTransaction(m_DbContext.Database.BeginTransaction());
        }

        /// <summary>
        /// Whether object has been disposed
        /// </summary>
        private bool m_disposed = false;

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
            if (!this.m_disposed)
            {
                if (disposing)
                {
                    //managed resources
                    m_DbContext.Dispose();
                }
                //unmanaged resources
            }
            m_disposed = true;
        }            
    }
}
