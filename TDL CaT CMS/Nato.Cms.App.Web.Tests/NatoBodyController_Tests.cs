using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for the <see cref="NatoBodyController"/>
    /// </summary>
    [TestClass]
    public class NatoBodyController_Tests
    {
        /// <summary>
        /// Ensures that the controller returns a view containing a model with correct number of 
        /// </summary>
        [TestMethod]
        public void IndexActionContainsModels_Test()
        {
            var natoBodies = new NatoBody[] {new NatoBody("Allied Command Operations", 1) {Abbreviation = "ACO"}, new NatoBody("Allied Command Transformation", 2) {Abbreviation = "ACT"}};

            var repository = new Mock<IParticipatingEntityRepository>();
            repository
                .Setup(r=>r.Get<NatoBody>(false))
                .Returns(natoBodies);

            var controller = new NatoBodyController(repository.Object);
            var viewResult = controller.Index() as ViewResult;
            var viewModel = viewResult.Model as IEnumerable<NatoBodyViewModel>;

            Assert.AreEqual(2,viewModel.Count());

        }

        /// <summary>
        /// Ensure that the domain models are converted correctly to view models
        /// </summary>
        [TestMethod]
        public void IndexActionConvertsDomainModel_Test()
        {
            int expectedId = 1;
            string expectedName = "Allied Command Transformation", expectedAbbreviation = "ACT";

            var natoBodies = new NatoBody[]
            {new NatoBody(expectedName, expectedId) {Abbreviation = expectedAbbreviation},};

            var repository = new Mock<IParticipatingEntityRepository>();
            repository
                .Setup(r => r.Get<NatoBody>(false))
                .Returns(natoBodies);

            var controller = new NatoBodyController(repository.Object);
            var viewResult = controller.Index() as ViewResult;
            var viewModel = viewResult.Model as IEnumerable<NatoBodyViewModel>;

            var item = viewModel.First();

            Assert.AreEqual(expectedId, item.Id);
            Assert.AreEqual(expectedName, item.Name);
            Assert.AreEqual(expectedAbbreviation, item.Abbreviation);
        }

        /// <summary>
        /// Ensure that the default new action of controller returns a view with an empty model for editing
        /// </summary>
        [TestMethod]
        public void NewActionDefaultActionReturnsEmptyModel_Test()
        {
            var controller = new NatoBodyController(null);
            var view = controller.New() as ViewResult;
            var model = view.Model as NatoBodyViewModel;
            Assert.AreEqual(default(int),model.Id);
        }
        
        /// <summary>
        /// Ensure that when the controller fails to save the new NATO body that it returns the new view with model still intact
        /// </summary>
        [TestMethod]
        public void NewActionThrowsExceptionReturnsNewViewWithModel_Test()
        {
            var repository = new Mock<IParticipatingEntityRepository>();
            repository.Setup(r => r.Save(It.IsAny<NatoBody>()))
                .Throws<Exception>();
            var controller = new NatoBodyController(repository.Object);

            var model = new NatoBodyViewModel() {Id = 1, Abbreviation = "ACO",Name = "Allied Command Operation"};

            var view = controller.New(model) as ViewResult;
            var returnedModel = view.Model as NatoBodyViewModel;

            Assert.AreEqual(model, returnedModel);

        }

        /// <summary>
        /// Enures that the new action will convert the view model into the domain model correctly
        /// </summary>
        [TestMethod]
        public void NewActionConvertsModelForRepositoryCorrectly_Test()
        {
            var natoBodies = new List<ParticipatingEntity>();

            var repository = new Mock<IParticipatingEntityRepository>();
            repository.Setup(r => r.Save(It.IsAny<ParticipatingEntity>()))
                .Callback<ParticipatingEntity>(natoBodies.Add);

            var controller = new NatoBodyController(repository.Object);
            var viewModel = new NatoBodyViewModel() {Id = 0, Abbreviation = "ACO", Name = "Allied Command Operation"};
            controller.New(viewModel);
            var newBody = natoBodies.First();
            Assert.AreEqual(viewModel.Name, newBody.Name);
            Assert.AreEqual(viewModel.Abbreviation,newBody.Abbreviation);

        }

        /// <summary>
        /// Ensure that the action redirects to the index when save is successful
        /// </summary>
        [TestMethod]
        public void NewActionSuccessRedirectsToIndex_Test()
        {

            var repository = new Mock<IParticipatingEntityRepository>();
            repository.Setup(r => r.Save(It.IsAny<ParticipatingEntity>()));

            var controller = new NatoBodyController(repository.Object);
            var viewModel = new NatoBodyViewModel() { Id = 0, Abbreviation = "ACO", Name = "Allied Command Operation" };
            var redirectResult =  controller.New(viewModel) as RedirectToRouteResult;

            Assert.IsNotNull(redirectResult);
            Assert.AreEqual(redirectResult.RouteValues["action"], "Index");
            
        }

        /// <summary>
        /// Ensure that if a model fails validation the controller returns the new view with model still intact
        /// </summary>
        [TestMethod]
        public void NewActionModelStateErrorReturnsViewWithModel_Test()
        {
            var expectedAcronym  = "ACO";
            var expectedName = "Allied Command Operations";

            var model = new NatoBodyViewModel() {Name = expectedName, Abbreviation = expectedAcronym};

            var repository = new Mock<IParticipatingEntityRepository>();
            repository.Setup(r => r.Save(It.IsAny<ParticipatingEntity>()));

            var controller = new NatoBodyController(repository.Object);
            controller.ModelState.AddModelError("test", "test");

            var actionResult = controller.New(model) as ViewResult;

            Assert.AreEqual(model, actionResult.Model);

        }

    }
}
