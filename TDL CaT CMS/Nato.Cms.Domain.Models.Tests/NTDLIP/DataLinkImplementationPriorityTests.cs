using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Models.Tests.NTDLIP
{
    [TestClass]
    public class DataLinkImplementationPriorityTests
    {
        [TestMethod]
        public void NewPriorityTest()
        {
            const string name = "test";

            DataLinkImplementationPriority dataLinkImplementationPriority = new DataLinkImplementationPriority(name, 1);

            Assert.AreEqual(name, dataLinkImplementationPriority.Name);
        }
    }
}
