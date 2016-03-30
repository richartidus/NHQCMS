using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Repositories.Migrations.Operation;

namespace Nato.Cms.Domain.Repositories.Tests
{
    /// <summary>
    /// Tests for <see cref="SqlServerObjectIdentifierBracketer"/>
    /// </summary>
    [TestClass]
    public class SqlServerObjectIdentifierBracketer_Tests
    {
        /// <summary>
        /// Ensure bracketer can handle object names when only name of the object is supplied
        /// </summary>
        [TestMethod]
        public void BracketWhenNameOnlySupplied_Test()
        {
            var tableName = new SqlServerObjectIdentifierBracketer();

            string supplied = "table", expected = "[table]";

            Assert.AreEqual(expected, tableName.BracketName(supplied));
        }

        /// <summary>
        /// Ensure identifiers with schema and object name supplied are bracketed correctly
        /// </summary>
        [TestMethod]
        public void BracketWhenObjectAndSchemaNameSupplied_Test()
        {
            var tableName = new SqlServerObjectIdentifierBracketer();

            string supplied = "schema.table", expected = "[schema].[table]";

            Assert.AreEqual(expected, tableName.BracketName(supplied));
        }

        /// <summary>
        /// Ensure identifiers where the database, schema and object names are supplied are bracketed correctly
        /// </summary>
        [TestMethod]
        public void EscapeTableNameWithSchemaNameAndDbName_Test()
        {
            var tableName = new SqlServerObjectIdentifierBracketer();

            string supplied = "db.schema.table", expected = "[db].[schema].[table]";

            Assert.AreEqual(expected, tableName.BracketName(supplied));
        }
    }
}
