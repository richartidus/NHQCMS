using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.NTDLIP.Controllers;
using Nato.Cms.App.Web.Tests.NTDLIP.Mocks;

namespace Nato.Cms.App.Web.Tests.NTDLIP
{
    [TestClass]
    public class MainViewControllerTests
    {
        [TestMethod]
        public void IndexExists()
        {
            var facade = FacadeMocker.MockFacade();
            var controller = new MainViewController(facade.Object);
            var result = controller.Index();

            Assert.IsInstanceOfType(result,typeof(ActionResult));
        }
    }
}
