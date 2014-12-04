using System;
using System.Collections.Generic;
using System.Linq;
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
    }
}
