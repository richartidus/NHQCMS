using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the <see cref="NhqGroup" /> domain model.
    /// </summary>
    [TestClass]
    public class NhqGroup_Tests
    {
        /// <summary>
        /// A valid <see cref="DataStoreEntityBase.Id"/> value for use in tests.
        /// </summary>
        private const int VALID_GROUP_ID = 1;

        /// <summary>
        /// A valid <see cref="Group.Name"/> value for use in tests.
        /// </summary>
        private const string VALID_GROUP_NAME = "C3 Board";

        /// <summary>
        /// A valid <see cref="Group.FullName"/> value for use in tests.
        /// </summary>
        private const string VALID_GROUP_FULLNAME = "CONSULTATION, COMMAND AND CONTROL BOARD (C3B)";

        /// <summary>
        /// Ensures that the <see cref="Group.Ac322GroupIdentification"/> property returns <see cref="Group.Name"/>
        /// when <see cref="Group.FullName"/> is null.
        /// </summary>
        [TestMethod]
        public void Ac322GroupIdentification_NullFullName_Test()
        {
            var group = new NhqGroup(VALID_GROUP_ID, VALID_GROUP_NAME)
            {
                FullName = null
            };
            
            Assert.AreEqual(VALID_GROUP_NAME, group.Ac322GroupIdentification);
        }

        /// <summary>
        /// Ensures that the <see cref="Group.Ac322GroupIdentification"/> property returns <see cref="Group.Name"/>
        /// when <see cref="Group.FullName"/> is white space.
        /// </summary>
        [TestMethod]
        public void Ac322GroupIdentification_WhitespaceFullName_Test()
        {
            var group = new NhqGroup(VALID_GROUP_ID, VALID_GROUP_NAME)
            {
                FullName = "   \n\r   "
            };

            Assert.AreEqual(VALID_GROUP_NAME, group.Ac322GroupIdentification);
        }

        /// <summary>
        /// Ensures that the <see cref="Group.Ac322GroupIdentification"/> property returns <see cref="Group.FullName"/>
        /// when it contains a string which is not null or whitespace.
        /// </summary>
        [TestMethod]
        public void Ac322GroupIdentification_ValidFullName_Test()
        {
            var group = new NhqGroup(VALID_GROUP_ID, VALID_GROUP_NAME)
            {
                FullName = VALID_GROUP_FULLNAME
            };

            Assert.AreEqual(VALID_GROUP_FULLNAME, group.Ac322GroupIdentification);
        }
    }
}
