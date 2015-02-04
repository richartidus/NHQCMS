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
            DateTime review = DateTime.UtcNow.AddYears(2);
            DateTime release=DateTime.UtcNow;
            Service testService = new Service(name,1);
            PlatformVersion testVersion=new PlatformVersion(name,"test comment",null,null,1);
            Nation testNation = new Nation(name,1);
            User user= new User(1);

            Platform platform= new Platform(name,testService.Id,testNation.Id,testVersion.Id,null,review,user.Id,release,null,1);

            Assert.AreEqual(name,platform.Name);
            Assert.AreEqual(testService.Id,platform.ServiceId);
        }
    }
}
