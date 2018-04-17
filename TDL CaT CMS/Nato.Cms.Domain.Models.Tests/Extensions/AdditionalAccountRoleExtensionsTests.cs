using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Models.Tests.Extensions
{
    /// <summary>
    /// Tests for the <see cref="AdditionalAccountRoleExtensions"/> class.
    /// </summary>
    [TestClass]
    public class AdditionalAccountRoleExtensionsTests
    {
        /// <summary>
        /// Ensures that providing a <see cref="AdditionalRole.Chairperson"/> returns
        /// a <see cref="PermissionRole.Chairperson"/>.
        /// </summary>
        [TestMethod]
        public void AccountPermissionRole_GivenChairperson_ReturnsChairperson()
        {
            const PermissionRole expectedRole = PermissionRole.Chairperson;
            var additionalRole = AdditionalAccountRoleModels.GetValidAdditionalAccountRole("Chairperson", AdditionalRole.Chairperson);

            Assert.AreEqual(expectedRole, additionalRole.AccountPermissionRole());
        }

        /// <summary>
        /// Ensures that providing a <see cref="AdditionalRole.ViceChairperson"/> returns
        /// a <see cref="PermissionRole.ViceChairperson"/> role.
        /// </summary>
        [TestMethod]
        public void AccountPermissionRole_GivenViceChairperson_ReturnsViceChairperson()
        {
            const PermissionRole expectedRole = PermissionRole.ViceChairperson;
            var additionalRole = AdditionalAccountRoleModels.GetValidAdditionalAccountRole("Vice-Chairperson", AdditionalRole.ViceChairperson);

            Assert.AreEqual(expectedRole, additionalRole.AccountPermissionRole());
        }

        /// <summary>
        /// Ensures that providing a <see cref="AdditionalRole.CoChairperson"/> returns
        /// a <see cref="PermissionRole.Chairperson"/> role.
        /// </summary>
        [TestMethod]
        public void AccountPermissionRole_GivenCoChairperson_ReturnsChairperson()
        {
            const PermissionRole expectedRole = PermissionRole.Chairperson;
            var additionalRole = AdditionalAccountRoleModels.GetValidAdditionalAccountRole("Co-Chairperson", AdditionalRole.CoChairperson);

            Assert.AreEqual(expectedRole, additionalRole.AccountPermissionRole());
        }

        /// <summary>
        /// Ensures that providing a <see cref="AdditionalRole.Secretary"/> returns
        /// a <see cref="PermissionRole.ViceChairperson"/> role.
        /// </summary>
        [TestMethod]
        public void AccountPermissionRole_GivenSecretary_ReturnsViceChairperson()
        {
            const PermissionRole expectedRole = PermissionRole.ViceChairperson;
            var additionalRole = AdditionalAccountRoleModels.GetValidAdditionalAccountRole("Secretary", AdditionalRole.Secretary);

            Assert.AreEqual(expectedRole, additionalRole.AccountPermissionRole());
        }

        /// <summary>
        /// Ensures that providing a <see cref="AdditionalRole.CoViceChairperson"/> returns
        /// a <see cref="PermissionRole.ViceChairperson"/> role.
        /// </summary>
        [TestMethod]
        public void AccountPermissionRole_GivenCoViceChairperson_ReturnsCoViceChairperson()
        {
            const PermissionRole expectedRole = PermissionRole.ViceChairperson;
            var additionalRole = AdditionalAccountRoleModels.GetValidAdditionalAccountRole("CoViceChairperson", AdditionalRole.CoViceChairperson);

            Assert.AreEqual(expectedRole, additionalRole.AccountPermissionRole());
        }
    }
}
