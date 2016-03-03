using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Tests.MockModels;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests.ModelTests
{
    /// <summary>
    /// Tests for the <see cref="MilitaryServiceViewModel"/> class.
    /// </summary>
    [TestClass]
    public class MilitaryServiceViewModelTests
    {
        /// <summary>
        /// Ensure that the View Model can build a Domain Model.
        /// </summary>
        [TestMethod]
        public void ToDomainModel_ReturnsDomainModel_WithValueOfViewModel()
        {
            var viewModel = MilitaryServiceViewModels.GetValidMilitaryServiceViewModel(37);

            var domainModel = viewModel.ToDomainModel();

            Assert.AreEqual(viewModel.Id, domainModel.Id);
            Assert.AreEqual(viewModel.Abbreviation, domainModel.Abbreviation);
            Assert.AreEqual(viewModel.Name, domainModel.Name);
            Assert.AreEqual(viewModel.Archived, domainModel.Archived);
        }
    }
}
