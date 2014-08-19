using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain.Tests.Mocks;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the <see cref="DatabaseEntityBase"/> abstract class
    /// </summary>
    [TestClass]
    public class DatabaseEntityBase_Tests
    {

        /// <summary>
        /// Ensures object can determine it was loaded from datastore
        /// </summary>
        [TestMethod]
        public void IsFromDataStore_Test()
        {
            var entity = new DatabaseEntityBaseMock();
            entity.Id = Guid.NewGuid();
            Assert.IsTrue(entity.IsFromDataStore());
        }

        /// <summary>
        /// Ensure object can determine it was not loaded from datastore
        /// </summary>
        [TestMethod]
        public void IsNotFromDataStore_Test()
        {
            var entity = new DatabaseEntityBaseMock();
            entity.Id = default(Guid);
            Assert.IsFalse(entity.IsFromDataStore());
        }
    }
}
