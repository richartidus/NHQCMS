using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Models.Domain.Tests.NTDLIP
{
    [TestClass]
    public class CategoryTests
    {
        [TestMethod]
        public void TestNewCategory()
        {
            const string name = "test";

            DataLinkCategory category = new DataLinkCategory(name, 1);

            Assert.AreEqual(name, category.Name);
        }
    }
}
