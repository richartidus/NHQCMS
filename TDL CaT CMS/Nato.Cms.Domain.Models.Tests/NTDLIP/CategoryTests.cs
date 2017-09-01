using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models.NTDLIP;

namespace Nato.Cms.Domain.Models.Tests.NTDLIP
{
    [TestClass]
    public class CategoryTests
    {
        [TestMethod]
        public void TestNewCategory()
        {
            const string name = "test";

            DataLinkCategory category = new DataLinkCategory(name, 1);

            Assert.AreNotEqual(name, category.Name);
        }
    }
}
