using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Controllers;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data.Repositories;
using Moq;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for the <see cref="NationController"/> 
    /// </summary>
    [TestClass]
    public class NationController_Tests
    {
        /// <summary>
        /// Ensure calling New action of controller returns the New view
        /// </summary>
        [TestMethod]
        public void NewActionReturnsNewView_Test()
        {
            var mockCommunityRepo = new Mock<ICommunityRepository>();

            var controller = new NationController(null, mockCommunityRepo.Object);
            var view = controller.New() as ViewResult;
            Assert.AreEqual("New",view.ViewName);
        }

        /// <summary>
        /// Ensure the model is when invoking the New action without parameters
        /// </summary>
        [TestMethod]
        public void NewActionViewEmptyModel_Test()
        {
            var mockCommunityRepo = new Mock<ICommunityRepository>();

            var controller = new NationController(null, mockCommunityRepo.Object);
            var view = controller.New() as ViewResult;
            var model = view.Model as NationViewModel;
            var isEmpty = model.Id == default(int) && model.Name == default(string) && model.Abbreviation == default(string) && model.ShortAbbreviation == default(string);
            Assert.IsTrue(isEmpty);        
        }
    }
}
