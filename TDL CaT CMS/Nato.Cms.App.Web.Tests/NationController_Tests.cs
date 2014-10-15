using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Controllers;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data.Repositories;
using Moq;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Data;
using System.Net;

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
            //TODO: Remove this test as can only check the name of the view if the overload where name is specified is used
            var mockCommunityRepo = BuildMockCommunityRepository();
            var controller = new NationController(null, mockCommunityRepo.Object);
            
            var view = controller.New() as ViewResult;
            Assert.AreEqual("New",view.ViewName);
        }

        /// <summary>
        /// Ensure the view is returned with a model appropriate for creating a new nation 
        /// </summary>
        [TestMethod]
        public void NewActionViewEmptyModel_Test()
        {
            var mockCommunityRepo = BuildMockCommunityRepository();

            var controller = new NationController(null, mockCommunityRepo.Object);
            var view = controller.New() as ViewResult;
            
            var model = view.Model as NationViewModel;
            var isEmpty = model.Id == default(int) && model.Name == default(string) && model.Abbreviation == default(string) && model.ShortAbbreviation == default(string);
            Assert.AreEqual(3,model.Communities.Count());
            Assert.IsTrue(isEmpty);        
        }

        /// <summary>
        /// Builds a mock community repository for use in tests
        /// </summary>
        /// <returns></returns>
        private static Mock<ICommunityRepository> BuildMockCommunityRepository()
        {
            var mockCommunityRepo = new Mock<ICommunityRepository>();
            mockCommunityRepo.Setup(m => m.Get()).Returns
                (
                    new List<Community>()
                    {
                        new Community("NATO"),
                        new Community("EAPC"),
                        new Community("PfP")
                    }
                );
            return mockCommunityRepo;
        }

        /// <summary>
        /// Ensure that the new nation view model is saved to the repository 
        /// </summary>
        [TestMethod]
        public void NewActionModelSupplied_Test()
        {

            int callCount = 0;
            
            var mockNationRepo = new Mock<INationRepository>();

            mockNationRepo.Setup(repo =>repo.Save(It.IsAny<Nation>())).Callback<Nation>
                (n=> callCount++);
            
            var viewModel = new NationViewModel() { Abbreviation = "GBR", ShortAbbreviation = "UK", CommunityId = 2, Name = "United Kingdom" };
            var controller = new NationController(mockNationRepo.Object, BuildMockCommunityRepository().Object);

            var returnedAction = controller.New(viewModel);

            Assert.AreEqual(1, callCount);
            Assert.IsNotNull(returnedAction as RedirectToRouteResult);
        }

        /// <summary>
        /// Ensure that when a poor view model is passed to the controller it fails validation
        /// </summary>
        [TestMethod]
        public void NewActionFailValidation_Test()
        {

            var saveCallCount = 0;
            var mockNationRepository = new Mock<INationRepository>();
            
            mockNationRepository.Setup(r => r.Save(It.IsAny<Nation>()))
                .Callback<Nation>(n => saveCallCount++);

            var viewModel = new NationViewModel() { };
            var controller = new NationController(null, BuildMockCommunityRepository().Object);
            controller.ModelState.AddModelError("test", "test");
            var actionResult = controller.New(viewModel) as ViewResult;

            Assert.AreEqual(actionResult.Model,viewModel);
            Assert.AreEqual(0, saveCallCount);


        }

        /// <summary>
        /// Ensure that index action returns a view with appropriate data
        /// </summary>
        [TestMethod]
        public void IndexAction_Test()
        {
            var mockNationRepo = new Mock<INationRepository>();

            var nato = new Community("NATO");

            mockNationRepo.Setup(m => m.Get()).Returns
                (
                    new List<Nation>()
                    {
                        new Nation("United States"){Abbreviation="USA",ShortAbbreviation="US",Community=nato},
                        new Nation("United Kingdom"){Abbreviation="GBR",ShortAbbreviation="UK",Community=nato},
                        new Nation("Germany"){Abbreviation="DEU",ShortAbbreviation="DE",Community=nato},
                        new Nation("France"){Abbreviation="FRA",ShortAbbreviation="FR",Community=nato},
                        new Nation("Belgium"){Abbreviation="BEL",ShortAbbreviation="BE",Community=nato},
                        new Nation("Spain"){Abbreviation="ESP",ShortAbbreviation="ES",Community=nato},
                        new Nation("Italy"){Abbreviation="ITA",ShortAbbreviation="IT",Community=nato}
                        
                    }
                );

            var controller = new NationController(mockNationRepo.Object,null);
            var view = controller.Index() as ViewResult;
            var model = view.Model as IEnumerable<NationViewModel>;
            
            Assert.AreEqual(7,model.Count());
        }

        /// <summary>
        /// Test to ensure if a nation does not exist that update action returns bad request status code
        /// </summary>
        [TestMethod]
        public void UpdatingNationNotExistRequest()
        {

            var mockNationRepo = new Mock<INationRepository>();
            mockNationRepo.Setup(repo => repo.Get(It.IsAny<int>())).Throws<EntityNotFoundException>();
           
            var controller = new NationController(mockNationRepo.Object, null);
            var httpStatusErrorResult = controller.Update(1) as HttpStatusCodeResult;
            Assert.AreEqual(HttpStatusCode.NotFound, (HttpStatusCode)httpStatusErrorResult.StatusCode);
        }

        /// <summary>
        /// Ensure that action to update a nation with a view model result in a call to the repository and that the view is redirected
        /// </summary>
        [TestMethod]
        public void UpdateNation_Test()
        {
            var mockNationRepo = new Mock<INationRepository>();
            var saveCallCount = 0;
            mockNationRepo.Setup(r => r.Save(It.IsAny<Nation>()))
                .Callback<Nation>(n => saveCallCount++);

            var viewModel = new NationViewModel() { Id = 1, Name = "United Kingdom", Abbreviation = "GBR", ShortAbbreviation = "GB" };
            var controller = new NationController(mockNationRepo.Object,BuildMockCommunityRepository().Object);

            var result = controller.Update(viewModel) as RedirectToRouteResult;

            Assert.AreEqual(saveCallCount, 1);
            Assert.IsNotNull(result);

        }

        /// <summary>
        /// Ensures that the controller handles models that fail validation correctly
        /// </summary>
        [TestMethod]
        public void UpdateNationModelFailsValidation_Test()
        {
             var mockNationRepo = new Mock<INationRepository>();
            var saveCallCount = 0;
            mockNationRepo.Setup(r => r.Save(It.IsAny<Nation>()))
                .Callback<Nation>(n => saveCallCount++);
            
            var viewModel = new NationViewModel();
            var controller = new NationController(mockNationRepo.Object, BuildMockCommunityRepository().Object);
            controller.ModelState.AddModelError("test", "test");

            var actionResult = controller.Update(viewModel) as ViewResult;

            Assert.AreEqual(0, saveCallCount);
            Assert.AreEqual(actionResult.Model, viewModel);

        }

        /// <summary>
        /// Ensure that when the controller handles an unexcepted exception gracefully
        /// </summary>
        [TestMethod]
        public void UpdateNationExceptionThrown_Test()
        {
            var mockNationRepo = new Mock<INationRepository>();

            mockNationRepo.Setup(r => r.Save(It.IsAny<Nation>()))
                .Throws<Exception>();


            var viewModel = new NationViewModel() {Name = "Test",Abbreviation="TES",ShortAbbreviation="TE" };
            var controller = new NationController(mockNationRepo.Object, BuildMockCommunityRepository().Object);

            var actionResult = controller.Update(viewModel)as ViewResult;

            Assert.AreEqual(actionResult.Model, viewModel);


        }
    
    }
}
