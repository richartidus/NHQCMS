using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Builders;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests.Builders
{
    /// <summary>
    /// Tests for the <see cref="MilitaryServiceViewModelBuilder"/> class.
    /// </summary>
    [TestClass]
    public class MilitaryServiceViewModelBuilderTests
    {
        /// <summary>
        /// Test that providing a military service and calling <see cref="MilitaryServiceViewModelBuilder.Build"/>
        /// Associates the correct Id.
        /// </summary>
        [TestMethod]
        public void Build_GivenMilitaryService_AssociatesId()
        {
            var militaryService = GetTestMilitaryService();
            var viewModel = MilitaryServiceViewModelBuilder
                .NewBuilder()
                .CreateViewModel(militaryService)
                .Build();
            Assert.AreEqual(militaryService.Id, viewModel.Id);
        }

        /// <summary>
        /// Test that providing a military service and calling <see cref="MilitaryServiceViewModelBuilder.Build"/>
        /// Associates the correct name property.
        /// </summary>
        [TestMethod]
        public void Build_GivenMilitaryService_AssociatedName()
        {
            var militaryService = GetTestMilitaryService();
            var viewModel = MilitaryServiceViewModelBuilder
                .NewBuilder()
                .CreateViewModel(militaryService)
                .Build();
            Assert.AreEqual(militaryService.Name, viewModel.Name);
        }

        /// <summary>
        /// Test that providing a military service and calling <see cref="MilitaryServiceViewModelBuilder.Build"/>
        /// Associates the correct abbreviation value.
        /// </summary>
       [TestMethod]
       public void Build_GivenMilitaryService_AssociatesAbbreviation()
        {
            var militaryService = GetTestMilitaryService();
            var viewModel = MilitaryServiceViewModelBuilder
                .NewBuilder()
                .CreateViewModel(militaryService)
                .Build();
            Assert.AreEqual(militaryService.Abbreviation, viewModel.Abbreviation);
        }

        /// <summary>
        /// Test that providing a military service and calling <see cref="MilitaryServiceViewModelBuilder.Build"/>
        /// Associates the correct archived value.
        /// </summary>
        [TestMethod]
        public void Build_GivenMilitaryService_AssociatesArchived()
        {
            var militaryService = GetTestMilitaryService();
            var viewModel = MilitaryServiceViewModelBuilder
                .NewBuilder()
                .CreateViewModel(militaryService)
                .Build();
            Assert.AreEqual(militaryService.Archived, viewModel.Archived);
        }

        /// <summary>
        /// Return a new <see cref="MilitaryService"/> for test cases.
        /// </summary>
        /// <returns>Test <see cref="MilitaryService"/> for test cases. </returns>
        private MilitaryService GetTestMilitaryService()
        {
            return new MilitaryService(32)
            {
                Abbreviation = "ATS",
                Name = "A Test Service",
                Archived = true
            };
        }
    }
}
