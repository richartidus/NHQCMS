using System;
using System.Collections.Generic;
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
        /// <param name="connectionStringName">Name of the connection the config file</param>
        protected EntityFrameworkRepositoryBase(string connectionStringName)
        {
            var factory = new CmsDbContextFactory();
            m_DbContext = factory.Create(connectionStringName);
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
