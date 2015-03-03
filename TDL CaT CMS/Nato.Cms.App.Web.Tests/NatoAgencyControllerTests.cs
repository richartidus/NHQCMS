using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;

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
            //var repo = 

            var controller = new NatoAgencyController();

        }

    }
}
