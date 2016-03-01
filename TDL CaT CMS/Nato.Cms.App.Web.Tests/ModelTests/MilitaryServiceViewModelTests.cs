using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models;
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
        /// Id of the test <see cref="MilitaryService"/>.
        /// </summary>
        private const int MilitaryServiceId = 37;

        /// <summary>
        /// Name of the test <see cref="MilitaryService"/>.
        /// </summary>
        private const string Name = "A Test Service";

        /// <summary>
        /// Abbreviation of the test <see cref="MilitaryService"/>.
        /// </summary>
        private const string Abbreviation = "ATS";

        /// <summary>
        /// Archive setting of the test <see cref="MilitaryService"/>.
        /// </summary>
        private const bool Archived = true;

        /// <summary>
        /// Ensure that the View Model can build a Domain Model.
        /// </summary>
        [TestMethod]
        public void ToDomainModel_ReturnsDomainModel_WithValueOfViewModel()
        {
            var viewModel = GetTestMilitaryServiceViewModel();

            var domainModel = viewModel.ToDomainModel();

            Assert.AreEqual(MilitaryServiceId, domainModel.Id);
            Assert.AreEqual(Abbreviation, domainModel.Abbreviation);
            Assert.AreEqual(Name, domainModel.Name);
            Assert.AreEqual(Archived, domainModel.Archived);
        }

        /// <summary>
        /// Return a new <see cref="MilitaryServiceViewModel"/> for test cases.
        /// </summary>
        /// <returns>Test <see cref="MilitaryServiceViewModel"/> for test cases.</returns>
        private MilitaryServiceViewModel GetTestMilitaryServiceViewModel()
        {
            return new MilitaryServiceViewModel()
            {
                Id = MilitaryServiceId,
                Abbreviation = Abbreviation,
                Name = Name,
                Archived = Archived
            };
        }
    }
}
