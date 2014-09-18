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
            var entity = new DatabaseEntityBaseMock(Guid.NewGuid());
            Assert.IsTrue(entity.IsFromDataStore());
        }

        /// <summary>
        /// Ensure object can determine it was not loaded from datastore
        /// </summary>
        [TestMethod]
        public void IsNotFromDataStore_Test()
        {
            var entity = new DatabaseEntityBaseMock(default(Guid));
            Assert.IsFalse(entity.IsFromDataStore());
        }

        /// <summary>
        /// Ensure that the equals method takes references into account 
        /// </summary>
        [TestMethod]
        public void ReferenceEqualityCheck_Test()
        {
            var entity = new DatabaseEntityBaseMock(default(Guid));
            Assert.AreEqual(entity,entity);
        }

        /// <summary>
        /// Ensure equality check on a null object does not result in an exception
        /// </summary>
        [TestMethod]
        public void NullEqualityCheckNoException_Test()
        {
            var entity = new DatabaseEntityBaseMock(default(Guid));
            Assert.AreNotEqual(entity,null);
        }

        /// <summary>
        /// Ensure that objects with the same Id are equal
        /// </summary>
        [TestMethod]
        public void DatabaseIdEqualityCheck_Test()
        {
            var id = Guid.NewGuid();
            var entityone = new DatabaseEntityBaseMock(id);
            var entityTwo = new DatabaseEntityBaseMock(id);

            Assert.AreEqual(entityone, entityTwo);
        }

        /// <summary>
        /// Ensure that different entities with the same name do not pass the test
        /// </summary>
        [TestMethod]
        public void DifferentEntityTypesSameIdNotEqual_Test()
        {
            var id = Guid.NewGuid();
            var entityOne = new DatabaseEntityBaseMock(id);
            var entityTwo = new DatabaseEntityBaseMockTwo(id);

            Assert.AreNotEqual(entityOne, entityTwo);
        }
    }
}
