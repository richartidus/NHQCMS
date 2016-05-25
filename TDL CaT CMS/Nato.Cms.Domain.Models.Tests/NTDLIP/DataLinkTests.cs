using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Models.Tests.NTDLIP
{
    [TestClass]
    public class DataLinkTests
    {
        [TestMethod]
        public void TestNewDataLink()
        {
            DataLinkCategory cat = new DataLinkCategory("test", 1);
            const string name = "test";

            DataLink dataLink1 = new DataLink(name, null, 1);
            DataLink dataLink2 = new DataLink(name, cat, 2);

            Assert.AreEqual(name, dataLink1.Name);
            Assert.IsNull(dataLink1.Category);
            Assert.IsNotNull(dataLink2.Category);
        }
    }
}
