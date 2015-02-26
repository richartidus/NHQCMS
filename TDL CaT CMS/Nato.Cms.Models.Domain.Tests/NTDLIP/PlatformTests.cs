using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Models.Domain.Tests.NTDLIP
{
    [TestClass]
    public class PlatformTests
    {
        [TestMethod]
        public void TestNewPlatform()
        {
            const string name = "test";
           
            Service testService = new Service(name,1);
            Nation testNation = new Nation(name,1);
            Platform platform= new Platform(name,testNation,testService,1);

            Assert.AreEqual(name,platform.Name);
            Assert.AreEqual(testService,platform.Service);
        }
    }
}
