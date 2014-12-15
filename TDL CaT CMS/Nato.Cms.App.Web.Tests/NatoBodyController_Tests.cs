using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using System.Net;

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

        /// <summary>
        /// Test ensures that requesting carrying out the update action with an id returns the correct details for editing
        /// </summary>
        [TestMethod]
        public void UpdateActionWithIdReturnsCorrectViewModel_Test()
        {
            int expectedId = 3;
            string expectedName = "Allied Command Operations", expectedAbbreviation = "ACO";

            var natoBodies = new List<NatoBody>
            {
                new NatoBody(expectedName, expectedId) {Abbreviation = expectedAbbreviation},
                new NatoBody("Allied Command Transformations", 1) {Abbreviation = "ACT"},
            };

            var repository = new Mock<IParticipatingEntityRepository>();
            repository.Setup(r => r.Get<NatoBody>(It.IsAny<int>()))
                .Returns<int>(i=>natoBodies.FirstOrDefault(b=>b.Id==i));

            var controller = new NatoBodyController(repository.Object);

            var view = controller.Update(expectedId) as ViewResult;
            var model = view.Model as NatoBodyViewModel;
            Assert.AreEqual(expectedId,model.Id);
            Assert.AreEqual(expectedName,model.Name);
            Assert.AreEqual(expectedAbbreviation,model.Abbreviation);
        }

        /// <summary>
        /// Ensure that if the controller cannot find the nato body that it returns correct status code
        /// </summary>
        [TestMethod]
        public void UpdateActionNoNatoBodyFoundOnGet_Test()
        {

            var repository = new Mock<IParticipatingEntityRepository>();

            repository.Setup(r => r.Get<NatoBody>(It.IsAny<int>()))
                .Throws<EntityNotFoundException>();

            var controller = new NatoBodyController(repository.Object);
            var httpStatusErrorResult = controller.Update(2) as HttpStatusCodeResult;
            Assert.AreEqual(HttpStatusCode.NotFound,(HttpStatusCode)httpStatusErrorResult.StatusCode);
        }

        /// <summary>
        /// Ensure that once the controller updates the NATO body that it redirects to the index view
        /// </summary>
        [TestMethod]
        public void UpdateActionSucessRedirects_Test()
        {
            var viewModel = new NatoBodyViewModel()
            {
                Id = 1,
                Abbreviation = "BOP",
                Name = "Borwell Operations"
            };

            var repo = new Mock<IParticipatingEntityRepository>();
            repo.Setup(r => r.Save(It.IsAny<NatoBody>()));

           
            var controller = new NatoBodyController(repo.Object);
            var redirectResult   = controller.Update(viewModel) as RedirectToRouteResult;

            Assert.AreEqual("Index",redirectResult.RouteValues["action"]);

        }

        /// <summary>
        /// Test to ensure that if the model fails validation it returns the update view with model intact
        /// </summary>
        [TestMethod]
        public void UpdateActionValidationFailsReturnsUpdateViewWithModel_Test()
        {
            var viewModel = new NatoBodyViewModel()
            {
                Id = 1,
                Abbreviation = "BOP",
                Name = "Borwell Operation"
            };

            var controller = new NatoBodyController(null);
            controller.ModelState.AddModelError("Test","Error");
            var result = controller.Update(viewModel) as ViewResult;

            Assert.AreEqual(viewModel, result.Model);
        }

        /// <summary>
        /// Ensures the controller convert the view model correctly an stores it in the repository
        /// </summary>
        [TestMethod]
        public void UpdateActionAddsViewModelToRepository_Test()
        {
            var expectedId = 1;
            var expectedName = "Borwell Operation";
            var expectedAbbreviation = "BOP";

            var viewModel = new NatoBodyViewModel()
            {
                Id = expectedId,
                Name = expectedName,
                Abbreviation = expectedAbbreviation
            };

            ParticipatingEntity savedDomainModel = null;

            var repo = new Mock<IParticipatingEntityRepository>();

            repo.Setup(r => r.Save(It.IsAny<ParticipatingEntity>()))
                .Callback<ParticipatingEntity>(nb=>savedDomainModel =  nb);

            var controller = new NatoBodyController(repo.Object);
            controller.Update(viewModel);  
          
            Assert.AreEqual(expectedId,savedDomainModel.Id);
            Assert.AreEqual(expectedName, savedDomainModel.Name);
            Assert.AreEqual(expectedAbbreviation,savedDomainModel.Abbreviation);
        }


        /// <summary>
        /// Ensures that if an exception is throw by the repository that controller handles the problem gracefully
        /// </summary>
        [TestMethod]
        public void UpdateActionRepositoryThrowsExceptionReturnsUpdateViewWithModel_Test()
        {
            var viewModel = new NatoBodyViewModel()
            {
                Id= 1,
                Name="Borwell Operations",
                Abbreviation = "BOP"
            };

            var repo = new Mock<IParticipatingEntityRepository>();
            repo.Setup(r => r.Save(It.IsAny<ParticipatingEntity>()))
                .Throws<Exception>();

            var controller = new NatoBodyController(repo.Object);
            var result = controller.Update(viewModel) as ViewResult;
            Assert.AreEqual(viewModel, result.Model);
        }

    }
}
