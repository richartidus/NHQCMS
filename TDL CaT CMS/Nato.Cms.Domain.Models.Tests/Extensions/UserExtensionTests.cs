using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests.Extensions
{
    /// <summary>
    /// Tests for the <see cref="UserExtensions"/>.
    /// </summary>
    [TestClass]
    public class UserExtensionTests
    {
        /// <summary>
        /// Ensures that a valid status is returned.
        /// </summary>
        [TestMethod]
        public void GetUserStatus_WithValidStatus_ReturnStatus()
        {
            var mockUser = UserModels.GetValidUser(1);
            mockUser.Status = Enums.Statuses.Industry;

            const string expectedOutput = "Nation(GBR)";

            Assert.AreEqual(expectedOutput, mockUser.GetUserStatus());
        }

        /// <summary>
        /// Ensures that null is returned when given null status.
        /// </summary>
        [TestMethod]
        public void GetUserStatus_WithInvalidStatus_ThrowsException()
        {
            var mockUser = UserModels.GetValidUser(1);
            mockUser.Status = 0;

            var expectedOutput = new NotSupportedException();

            try
            {
                Assert.AreEqual(expectedOutput, mockUser.GetUserStatus());
            }
            catch (NotSupportedException)
            {
                Assert.AreEqual(1, 1);
            }
        }
    }
}
