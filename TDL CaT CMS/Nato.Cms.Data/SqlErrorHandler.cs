using System;
using System.Collections.Generic;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Data
{
    /// <summary>
    /// Error codes used by SQL Server. http://technet.microsoft.com/en-us/library/aa937595(v=sql.80).aspx
    /// </summary>
    public enum SqlErrorCode
    {
        /// <summary>
        /// Used for errors that are not handled by our code.
        /// </summary>
        Unknown = 0,
        /// <summary>
        /// Cannot insert duplicate key row in object with unique index.
        /// </summary>
        UniqueIndexViolation = 2601,
        /// <summary>
        /// Violation of constraint. Cannot insert duplicate key in object.
        /// </summary>
        UniqueConstraintViolation = 2627
    }

    /// <summary>
    /// Static methods for working with SQL errors.
    /// </summary>
    public static class SqlErrorHandler
    {
        /// <summary>
        /// Checks a DbUpdateException for an inner SqlException and checks to see if the error is due to a duplicate entry.
        /// </summary>
        /// <param name="ex">The DbUpdateException to check for a unique error.</param>
        /// <returns>True if the error is caused due to a unique constraint. False otherwise.</returns>
        public static bool CheckForUniqueError(DbUpdateException ex)
        {
            var isUniqueError = false;

            if (ex.InnerException is UpdateException && ex.InnerException.InnerException is SqlException)
            {
                var sqlException = ex.InnerException.InnerException as SqlException;
                if (sqlException.Number == (int)SqlErrorCode.UniqueIndexViolation
                    || sqlException.Number == (int)SqlErrorCode.UniqueConstraintViolation)
                {
                    isUniqueError = true;
                }
            }

            return isUniqueError;
        }
    }
}
