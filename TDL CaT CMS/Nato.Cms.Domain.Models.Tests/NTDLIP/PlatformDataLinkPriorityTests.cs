using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Models.Tests.NTDLIP
{
    [TestClass]
    public class PlatformDataLinkPriorityTests
    {
        [TestMethod]
        public void TestNewPlatformDataLinkPriority()
        {
            var nation = new Nation("United Kingdom", 28);
            var service = new Service("Navy", 1);
            Platform platform = new Platform("F-16", nation, service, 1);
            DataLink dataLink = new DataLink("test", null, 1);
            DataLinkImplementationPriority dataLinkImplementationPriority = new DataLinkImplementationPriority(
                "test",
                1);

            DataLinkImplementationDetail test = new DataLinkImplementationDetail(
                platform,
                dataLink,
                dataLinkImplementationPriority,
                1);

            Assert.AreEqual(test.Platform, platform);
            Assert.AreEqual(test.DataLink, dataLink);
            Assert.AreEqual(test.DataLinkImplementationPriority, dataLinkImplementationPriority);
        }
    }
}
