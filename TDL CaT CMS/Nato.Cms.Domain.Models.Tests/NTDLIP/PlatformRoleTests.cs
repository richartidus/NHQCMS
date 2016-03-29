using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Models.Domain.Tests.NTDLIP
{
    [TestClass]
    public class PlatformRoleTests
    {
        [TestMethod]
        public void NewPlatformRoleTest()
        {
            const string name = "test";

            PlatformRole role = new PlatformRole(name, 1);

            Assert.AreEqual(name, role.Name);
        }
    }
}
