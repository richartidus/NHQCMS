using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Services.GroupServices;

namespace Nato.Cms.Domain.Services.Tests.GroupServices
{
    /// <summary>
    /// Tests for the <see cref="GroupService"/> class.
    /// </summary>
    [TestClass]
    public class GroupServiceTests
    {
        /// <summary>
        /// Ensures that providing null to the constructor throws a <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void GroupService_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var groupService = new GroupService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }
    }
}
