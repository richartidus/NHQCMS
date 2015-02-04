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

            Category category=new Category(name,1);

            Assert.AreEqual(name,category.Name);
        }
    }
}
