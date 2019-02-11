using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.NatoAgencies;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests.Controllers
{
    /// <summary>
    /// Contains unit tests for the Nato Agency controller
    /// </summary>
    [TestClass]
    public class NatoAgencyControllerTests
    {
        /// <summary>
        /// Gets or sets sample agencies for use in tests.
        /// </summary>
        private IEnumerable<NatoAgency> SampleAgencies { get; set; }

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Intialise()
        {
            var aco = new NatoBody("Allied Command Operations", 1);
            SampleAgencies = new List<NatoAgency>()
            {
                new NatoAgency("International Staff", aco, 1),
                new NatoAgency("International Military Staff", aco, 2),
                new NatoAgency("NHQC3 Staff", aco, 3),
                new NatoAgency("HQ JFC Brunssum", aco, 4),
                new NatoAgency("HQ JFC Naples", aco, 5),
                new NatoAgency("HQ Allied Air Command", aco, 6),
                new NatoAgency("HQ Allied Land Command", aco, 7),
            };
        }

        /// <summary>
        /// Checks that the view model is not null when there are no agencies to display
        /// </summary>
        [TestMethod]
        public void NatoAgencyIndexAction_ViewModelNotNullWhenNoAgencies()
        {
            var controller = BuildController(new List<NatoAgency>());

            var result = controller.Index() as ViewResult;
            var viewModel = result.Model as NatoAgencyViewModel;
            Assert.IsNotNull(viewModel);
        }

        /// <summary>
        /// Checks that index action will returns
        /// </summary>
        [TestMethod]
        public void NatoAgencyIndexAction_ViewModelContainsStoredAgencies()
        {
            var controller = BuildController(SampleAgencies);
            var model = RetrieveModelFromControllerAction<NatoAgencyViewModel>(() => controller.Index());
            Assert.AreEqual(SampleAgencies.Count(), model.Agencies.Count());
        }

        /// <summary>
        /// Ensure that the view model proerties are updated correctly
        /// </summary>
        [TestMethod]
        public void NatoAgencyIndexAction_ViewModelPropertiesPopulated()
        {
            var controller = BuildController(SampleAgencies);
            var model = RetrieveModelFromControllerAction<NatoAgencyViewModel>(() => controller.Index());

            var agencyViewModel = model.Agencies.ElementAt(0);
            var domainModel = SampleAgencies.ElementAt(0);

            AssertViewModelPropertiesMatchDomainModel(domainModel, agencyViewModel);
        }

        /// <summary>
        /// Ensure that the returned model details are correct
        /// </summary>
        [TestMethod]
        public void NatoAgencyUpdateGetAction_ReturnsCorrectModel()
        {
            var controller = BuildController(SampleAgencies);
            var model = RetrieveModelFromControllerAction<NatoAgencyItemViewModel>(() => controller.Update(1));
            var domainModel = SampleAgencies.First();

            AssertViewModelPropertiesMatchDomainModel(domainModel, model);
        }

        /// <summary>
        /// Ensures that the view model properties match the domain model.
        /// </summary>
        /// <param name="domainModel">The domain model to check.</param>
        /// <param name="agencyViewModel">The view model to check.</param>
        private static void AssertViewModelPropertiesMatchDomainModel(
            NatoAgency domainModel,
            NatoAgencyItemViewModel agencyViewModel)
        {
            Assert.AreEqual(domainModel.Id, agencyViewModel.Id);
            Assert.AreEqual(domainModel.Name, agencyViewModel.Name);
            Assert.AreEqual(domainModel.SeniorNatoBody.Name, agencyViewModel.SeniorBodyName);
            Assert.AreEqual(domainModel.SeniorNatoBody.Id, agencyViewModel.SeniorBodyId);
        }

        /// <summary>
        /// Builds controller for tests
        /// </summary>
        /// <param name="sampleAgencies">The sample agencies to register the mock repo with.</param>
        /// <returns>A built controller for use in tests.</returns>
        private NatoAgencyController BuildController(IEnumerable<NatoAgency> sampleAgencies)
        {
            var unitOfWork = new Mock<UnitOfWork>();
            var natoBodies = new List<NatoBody>()
            {
                new NatoBody("Allied Command Operations", 1),
                new NatoBody("Allied Command Transformations", 2)
            };

            var agencyRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<NatoAgency>, NatoAgency>(
                    sampleAgencies);

            var documentOwnerRepo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<NatoBody>, NatoBody>(natoBodies);

            var userRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<User>, User>(
                new List<User>
                {
                    UserModels.GetValidUser()
                });

            unitOfWork.RegisterMockRepository(agencyRepo.Object);
            unitOfWork.RegisterMockRepository(documentOwnerRepo.Object);
            unitOfWork.RegisterMockRepository(userRepo.Object);

            var controller = new NatoAgencyController(MockObject.Get<ILogger>(), unitOfWork.Object);
            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);

            return controller;
        }

        /// <summary>
        /// Executes the controller action and returns the view model
        /// </summary>
        /// <param name="controllerAction">Controller to act on</param>
        /// <returns>Model retrieved from action</returns>
        private TModel RetrieveModelFromControllerAction<TModel>(Expression<Func<ActionResult>> controllerAction)
            where TModel : class
        {
            var action = controllerAction.Compile();
            var result = action.Invoke() as ViewResult;
            var model = result.Model as TModel;
            return model;
        }
    }
}
