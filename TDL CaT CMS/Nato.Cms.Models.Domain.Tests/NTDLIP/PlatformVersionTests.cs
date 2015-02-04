using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Models.Domain.Tests.NTDLIP
{
    [TestClass]
    public class PlatformVersionTests
    {
        [TestMethod]
        public void TestNewPlatformVersion()
        {
            const string name = "test";
            const string comment="test comment";
            DateTime startDate = DateTime.UtcNow;
            DateTime endDate = DateTime.UtcNow.AddDays(1);

            PlatformVersion version1 = new PlatformVersion(name,comment,null,null,1);
            PlatformVersion version2=new PlatformVersion(name,comment,startDate,endDate,2);

            Assert.AreEqual(name,version1.Name);
            Assert.AreEqual(name,version2.Name);
            Assert.IsNull(version1.StartDate);
            Assert.AreEqual(startDate,version2.StartDate);
            Assert.IsNull(version1.EndDate);
            Assert.AreEqual(endDate,version2.EndDate);
        }
    }
}
