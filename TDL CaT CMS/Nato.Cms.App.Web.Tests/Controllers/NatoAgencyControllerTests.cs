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
using Nato.Cms.Domain.Models;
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
        private IEnumerable<NatoAgency> SampleAgencies { get; set; }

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
            var viewModel = result.Model as IEnumerable<NatoAgencyViewModel>;
            Assert.IsNotNull(viewModel);
        }

        /// <summary>
        /// Checks that index action will returns
        /// </summary>
        [TestMethod]
        public void NatoAgencyIndexAction_ViewModelContainsStoredAgencies()
        {
            var controller = BuildController(SampleAgencies);
            var model = RetrieveModelFromControllerAction<IEnumerable<NatoAgencyViewModel>>(() => controller.Index());
            Assert.AreEqual(SampleAgencies.Count(), model.Count());
        }

        /// <summary>
        /// Ensure that the view model proerties are updated correctly
        /// </summary>
        [TestMethod]
        public void NatoAgencyIndexAction_ViewModelPropertiesPopulated()
        {
            var controller = BuildController(SampleAgencies);
            var model = RetrieveModelFromControllerAction<IEnumerable<NatoAgencyViewModel>>(() => controller.Index());

            var agencyViewModel = model.ElementAt(0);
            var domainModel = SampleAgencies.ElementAt(0);

            AssertViewModelPropertiesMatchDomainModel(domainModel, agencyViewModel);
        }

        private static void AssertViewModelPropertiesMatchDomainModel(
            NatoAgency domainModel,
            NatoAgencyViewModel agencyViewModel)
        {
            Assert.AreEqual(domainModel.Id, agencyViewModel.Id);
            Assert.AreEqual(domainModel.Name, agencyViewModel.Name);
            Assert.AreEqual(domainModel.SeniorNatoBody.Name, agencyViewModel.SeniorBodyName);
            Assert.AreEqual(domainModel.SeniorNatoBody.Id, agencyViewModel.SeniorBodyId);
        }

        /// <summary>
        /// Ensure the index action doesn't return exceptions to the user
        /// </summary>
        [TestMethod]
        public void NatoAgencyIndexAction_ServerExceptionReturnedAsModelErrors()
        {
            var repo = new Mock<GenericRepository<NatoAgency>>();

            var exception = new Exception("Error reading database");

            repo.Setup(r => r.Get(false)).Throws(exception);
            var documentOwnerRepo = new Mock<GenericRepository<DocumentOwner>>();
            var controller = new NatoAgencyController(MockObject.Get<ILogger>(), MockObject.Get<UnitOfWork>());
            RetrieveModelFromControllerAction<IEnumerable<NatoAgencyViewModel>>(() => controller.Index());
            Assert.AreEqual(
                exception.Message,
                controller.ModelState.Values.FirstOrDefault().Errors.FirstOrDefault().ErrorMessage);
        }

        /// <summary>
        /// Ensure that the returned model details are correct
        /// </summary>
        [TestMethod]
        public void NatoAgencyUpdateGetAction_ReturnsCorrectModel()
        {
            var controller = BuildController(SampleAgencies);
            var model = RetrieveModelFromControllerAction<NatoAgencyViewModel>(() => controller.Update(1));
            var domainModel = SampleAgencies.First();

            AssertViewModelPropertiesMatchDomainModel(domainModel, model);
        }

        /// <summary>
        /// Ensure the update action doesn't return exceptions to the user
        /// </summary>
        [TestMethod]
        public void NatoAgencyUpdateGetAction_ServerExceptionReturnedAsModelerrors()
        {
            var repo = new Mock<GenericRepository<NatoAgency>>();

            var exception = new Exception("Error reading database");

            repo.Setup(r => r.Get(It.IsAny<int>())).Throws(exception);
            var documentOwnerRepo = new Mock<GenericRepository<DocumentOwner>>();

            var controller = new NatoAgencyController(MockObject.Get<ILogger>(), MockObject.Get<UnitOfWork>());

            RetrieveModelFromControllerAction<NatoAgencyViewModel>(() => controller.Update(0));
            Assert.AreEqual(
                exception.Message,
                controller.ModelState.Values.FirstOrDefault().Errors.FirstOrDefault().ErrorMessage);
        }

        /// <summary>
        /// Builds controller for tests
        /// </summary>
        private NatoAgencyController BuildController(IEnumerable<NatoAgency> sampleAgencies)
        {
            var agencyRepo =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<NatoAgency>, NatoAgency>(
                    sampleAgencies);

            var documentOwnerRepo = new Mock<GenericRepository<DocumentOwner>>();

            documentOwnerRepo.Setup(r => r.Get(false))
                .Returns(
                    new List<NatoBody>()
                    {
                        new NatoBody("Allied Command Operations", 1),
                        new NatoBody("Allied Command Transformations", 2)
                    });

            var controller = new NatoAgencyController(MockObject.Get<ILogger>(), MockObject.Get<UnitOfWork>());

            return controller;
        }

        /// <summary>
        /// Executes the controller action and returns the view model
        /// </summary>
        /// <param name="controller">Controller to act on</param>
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
