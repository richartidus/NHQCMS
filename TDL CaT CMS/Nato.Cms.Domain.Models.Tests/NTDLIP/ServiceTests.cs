using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Models.Tests.NTDLIP
{
    [TestClass]
    public class ServiceTests
    {
        [TestMethod]
        public void NewServiceTest()
        {
            const string name = "test";

            Service service = new Service(name, 1);

            Assert.AreEqual(name, service.Name);
        }
    }
}
