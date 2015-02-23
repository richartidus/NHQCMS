using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Models.Domain.Tests.NTDLIP
{
    [TestClass]
    public class PlatformDataLinkPriorityTests
    {
        [TestMethod]
        public void TestNewPlatformDataLinkPriority()
        {
            DateTime start = DateTime.UtcNow;
            DateTime end = DateTime.UtcNow.AddDays(2);
            Platform platform = new Platform("test", 1, 1, null, start, 1, end, 1, 1);
            DataLink dataLink = new DataLink("test", null, 1);
            DataLinkImplementationPriority dataLinkImplementationPriority=new DataLinkImplementationPriority("test",1);

            DataLinkImplementationDetail test = new DataLinkImplementationDetail(platform,dataLink, dataLinkImplementationPriority,1);

            Assert.AreEqual(test.Platform,platform);
            Assert.AreEqual(test.DataLink,dataLink);
            Assert.AreEqual(test.DataLinkImplementationPriority,dataLinkImplementationPriority);
        }
    }
}
