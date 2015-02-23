using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Models.Domain.Tests.NTDLIP
{
    [TestClass]
    public class DataLinkTests
    {
        [TestMethod]
        public void TestNewDataLink()
        {
            DataLinkCategory cat = new DataLinkCategory("test",1);
            const string name = "test";

            DataLink dataLink1 = new DataLink(name, null, 1);
            DataLink dataLink2 = new DataLink(name,cat.Id,2);

            Assert.AreEqual(name,dataLink1.Name);
            Assert.IsNull(dataLink1.CategoryId);
            Assert.IsNotNull(dataLink2.CategoryId);
        }
    }
}
