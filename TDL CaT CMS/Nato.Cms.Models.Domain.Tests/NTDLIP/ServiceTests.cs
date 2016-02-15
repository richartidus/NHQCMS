using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Models.Domain.Tests.NTDLIP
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
