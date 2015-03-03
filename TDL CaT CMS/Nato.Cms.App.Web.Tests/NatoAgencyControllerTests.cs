using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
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
        /// <summary>
        /// Checks that the view model is not null when there are no agencies to display
        /// </summary>
        [TestMethod]
        public void NatoAgencyIndexAction_ViewModelNotNullWhenNoAgencies()
        {
            var controller = new NatoAgencyController();
                     
            var result = controller.Index()as ViewResult;
            var viewModel = result.Model as IEnumerable<NatoAgencyViewModel>; 
            Assert.IsNotNull(viewModel);
        }

        /// <summary>
        /// Checks that index action will returns
        /// </summary>
        [TestMethod]
        public void NatoAgencyIndexAction_ViewModelContainsRetrievedAgencies()
        {
            var aco = new NatoBody("Allied Command Operations", 1);
            
            RepositoryMockingHelpers.GetMockedRepositoryWithSamples<INatoAgencyRepository, NatoAgency>(
                new List<NatoAgency>()
                {
                    new NatoAgency("International Staff",aco,1),
                    new NatoAgency("International Military Staff",aco,2),
                    new NatoAgency("NHQC3 Staff",aco,3),
                    new NatoAgency("HQ JFC Brunssum",aco,4),
                    new NatoAgency("HQ JFC Naples",aco,5),
                    new NatoAgency("HQ Allied Air Command",aco,6),
                    new NatoAgency("HQ Allied Land Command",aco,7),
                });
            
            Assert.Fail();

        }

    }
}
