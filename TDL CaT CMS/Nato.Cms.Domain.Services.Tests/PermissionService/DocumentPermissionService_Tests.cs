using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Domain.Services.Tests.PermissionService
{
    /// <summary>
    /// Service for check permissions between users and documents.
    /// </summary>
    [TestClass]
    public class DocumentPermissionService_Tests
    {
        /// <summary>
        /// Ensures that an exception is thrown when a user is not in the documents group.
        /// </summary>
        [TestMethod]
        public void UserNotInGroupThrows_Test()
        {

        }
    }
}
