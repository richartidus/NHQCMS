using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.Models.Domain.Tests.NTDLIP
{
    [TestClass]
    public class PriorityTests
    {
        [TestMethod]
        public void NewPriorityTest()
        {
            const string name = "test";

            Priority priority=new Priority(name,1);

            Assert.AreEqual(name,priority.Name);
        }
    }
}
