using System;
using System.Data.Entity.Core;
using System.Data.Entity.Infrastructure;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Domain.Repositories.Tests
{
    /// <summary>
    /// Ensures the SqlErrorHandle class behaves.
    /// </summary>
    [TestClass]
    public class SqlErrorHandler_Tests
    {
        /// <summary>
        /// Make sure the CheckForUniqueError method returns true when a unique constraint exception is passed in.
        /// </summary>
        [TestMethod]
        public void CheckForUniqueError_UniqueConstraint_Test()
        {
            var dbUpdateException = GetExceptionWithSqlException((int)SqlErrorCode.UniqueConstraintViolation);

            var isUniqueError = SqlErrorHandler.CheckForUniqueError(dbUpdateException);

            Assert.IsTrue(isUniqueError);
        }

        /// <summary>
        /// Make sure the CheckForUniqueError method returns true when a unique index exception is passed in.
        /// </summary>
        [TestMethod]
        public void CheckForUniqueError_UniqueIndex_Test()
        {
            var dbUpdateException = GetExceptionWithSqlException((int)SqlErrorCode.UniqueIndexViolation);

            var isUniqueError = SqlErrorHandler.CheckForUniqueError(dbUpdateException);

            Assert.IsTrue(isUniqueError);
        }

        /// <summary>
        /// Ensures that CheckForUniqueError does not return true when the SqlException is not a unique error.
        /// </summary>
        [TestMethod]
        public void CheckForUniqueError_NotUniqueError_Test()
        {
            var dbUpdateException = GetExceptionWithSqlException((int)SqlErrorCode.Unknown);

            var isUniqueError = SqlErrorHandler.CheckForUniqueError(dbUpdateException);

            Assert.IsFalse(isUniqueError);
        }

        /// <summary>
        /// Ensures false is returned when the first inner exception is not an UpdateException.
        /// </summary>
        [TestMethod]
        public void CheckForUniqueError_NotUpdateException_Test()
        {
            var notUpdateException = new Exception("Not an UpdateException.");
            var dbUpdateException = new DbUpdateException("Test Exception", notUpdateException);

            var isUniqueError = SqlErrorHandler.CheckForUniqueError(dbUpdateException);

            Assert.IsFalse(isUniqueError);
        }

        /// <summary>
        /// Ensures false is returned when the second inner exception is not an SqlException.
        /// </summary>
        [TestMethod]
        public void CheckForUniqueError_NotSqlException_Test()
        {
            var notSqlException = new Exception("Not an SqlException.");
            var updateException = new UpdateException("Test Exception", notSqlException);
            var dbUpdateException = new DbUpdateException("Test Exception", updateException);

            var isUniqueError = SqlErrorHandler.CheckForUniqueError(dbUpdateException);

            Assert.IsFalse(isUniqueError);
        }

        /// <summary>
        /// Gets a DbUpdateException with an inner UpdateException containing an inner SqlException with the passed error code.
        /// </summary>
        /// <param name="sqlErrorCode">The error code to use in the SqlException.</param>
        /// <returns>DbUpdateException containing an Update and Sql exception.</returns>
        public static DbUpdateException GetExceptionWithSqlException(int sqlErrorCode)
        {
            var sqlException = SqlExceptionMocker.MakeSqlException(sqlErrorCode);
            var updateException = new UpdateException("Test Exception", sqlException);
            var dbUpdateException = new DbUpdateException("Test Exception", updateException);

            return dbUpdateException;
        }
    }

    /// <summary>
    /// Mocker for the SqlException class. Taken from: https://gist.github.com/timabell/672719c63364c497377f.
    ///
    /// Workaround completely test-unfriendly sql error classes.
    /// Copy-paste from http://stackoverflow.com/a/1387030/10245
    /// Adjusted with updates in comments
    /// </summary>
    public class SqlExceptionMocker
    {
        public static SqlException MakeSqlException(int errorNumber)
        {
            var collection = Construct<SqlErrorCollection>(0);
            var error = Construct<SqlError>(
                1,
                errorNumber,
                (byte)2,
                (byte)3,
                "server name",
                "This is a Mock-SqlException",
                "proc",
                100);

            typeof(SqlErrorCollection)
                .GetMethod("Add", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(collection, new object[] { error });

            var e = typeof(SqlException)
                .GetMethod(
                    "CreateException",
                    BindingFlags.NonPublic | BindingFlags.Static,
                    null,
                    CallingConventions.ExplicitThis,
                    new[] { typeof(SqlErrorCollection), typeof(string) },
                    new ParameterModifier[] { })
                .Invoke(null, new object[] { collection, "7.0.0" }) as SqlException;

            return e;
        }

        private static T Construct<T>(int ctorIndex, params object[] p)
        {
            return (from ctor in typeof(T).GetConstructors(BindingFlags.NonPublic | BindingFlags.Instance)
                    where ctor.GetParameters().Count() == p.Count()
                    select (T)ctor.Invoke(p)).Single();
        }
    }
}
