using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Services.CommunityServices;
using System;

namespace Nato.Cms.Domain.Services.Tests.CommunityServices
{
    /// <summary>
    /// Test class for the <see cref="CommunityService"/> class.
    /// </summary>
    [TestClass]
    public class CommunityServiceTests
    {
        /// <summary>
        ///  Ensures that providing null to the constructor throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void CommunityService_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var communityService = new CommunityService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("unitOfWork", ex.ParamName);
            }
        }
    }
}
