using System.Data.Entity;

namespace Nato.Cms.Domain.Repositories
{
    /// <summary>
    /// Represents a transaction context within Entity Framework.
    /// </summary>
    internal class EntityFrameworkTransaction : ITransaction
    {
        /// <summary>
        /// The EF transaction to run methods against.
        /// </summary>
        private DbContextTransaction m_transaction;

        /// <summary>
        /// Allows use of a EF DbContextTransaction via an interface.
        /// </summary>
        /// <param name="transaction">The underlying transaction to run methods against.</param>
        public EntityFrameworkTransaction(DbContextTransaction transaction)
        {
            m_transaction = transaction;
        }

        /// <summary>
        /// Commits database changes to the database.
        /// </summary>
        public void Commit()
        {
            m_transaction.Commit();
        }

        /// <summary>
        /// Reverts any pending changes to the database.
        /// </summary>
        public void Rollback()
        {
            m_transaction.Rollback();
        }

        /// <summary>
        /// Dispose of this transaction.
        /// </summary>
        public void Dispose()
        {
            m_transaction.Dispose();
        }
    }
}
