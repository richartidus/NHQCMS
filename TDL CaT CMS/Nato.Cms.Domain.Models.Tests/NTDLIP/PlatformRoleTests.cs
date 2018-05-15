using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Models.Tests.NTDLIP
{
    /// <summary>
    /// Unit tests for <see cref="PlatformRole"/>.
    /// </summary>
    [TestClass]
    public class PlatformRoleTests
    {
        /// <summary>
        /// Ensures that when given a valid name, the name gets set.
        /// </summary>
        [TestMethod]
        public void CreateNewModel_WithValidName_SetName()
        {
            string platformRoleName = "PlatformRoleName";

            PlatformRole platformRole = new PlatformRole(
                platformRoleName);

            Assert.AreEqual(platformRole.Name, platformRoleName);
        }
    }
}
