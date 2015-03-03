using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data.Tests;
using Nato.Cms.Models.Domain;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;

namespace Nato.Cms.App.Web.Tests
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
            var repo =
                RepositoryMockingHelpers.GetMockedRepositoryWithSamples<INatoAgencyRepository, NatoAgency>(
                    new List<NatoAgency>());

            var controller = new NatoAgencyController(repo.Object);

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
            var repo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<INatoAgencyRepository, NatoAgency>(SampleAgencies);
            var controller = new NatoAgencyController(repo.Object);

            var model = ExecuteControllerAction(controller);

            Assert.AreEqual(SampleAgencies.Count(), model.Count());
        }

        /// <summary>
        /// Ensure that the view model proerties are updated correctly
        /// </summary> 
        [TestMethod]
        public void NatoAgencyIndexAction_ViewModelPropertiesPopulated()
        {
            var repo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<INatoAgencyRepository, NatoAgency>(SampleAgencies);
            var controller = new NatoAgencyController(repo.Object);
            var model = ExecuteControllerAction(controller);

            var agencyViewModel = model.ElementAt(0);
            var domainModel = SampleAgencies.ElementAt(0);

            Assert.AreEqual(domainModel.Id,agencyViewModel.Id);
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
            var repo = new Mock<INatoAgencyRepository>();

            var exception = new Exception("Error reading database");

            repo.Setup(r => r.Get(false)).Throws(exception);
            var controller = new NatoAgencyController(repo.Object);
            ExecuteControllerAction(controller);

            Assert.AreEqual(exception.Message,controller.ModelState.Values.FirstOrDefault().Errors.FirstOrDefault().ErrorMessage);

        }

        /// <summary>
        /// Executes the controller action and returns the view model
        /// </summary>
        /// <param name="controller">Controller to act on</param>
        /// <returns>Model retrieved from action</returns>
        private IEnumerable<NatoAgencyViewModel> ExecuteControllerAction(NatoAgencyController controller)
        {
            var result = controller.Index() as ViewResult;
            var model = result.Model as IEnumerable<NatoAgencyViewModel>;
            return model;
        }

    }
}
