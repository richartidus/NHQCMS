using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Converters;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Contains test for the configuration item model converter
    /// </summary>
    [TestClass]
    public class ConfigurationItemModelConverter_Tests
    {
        /// <summary>
        /// Ensures contverter can convert from domain model to view model
        /// </summary>
        [TestMethod]
        public void ConvertToConfigurationItemViewModel_Test()
        {
            var mockRepository = new Mock<GenericRepository<ConfigurationItemEdition>>()
            {
                DefaultValue = DefaultValue.Mock
            };
            var mockChangeProposalRepository = new Mock<GenericRepository<ChangeProposal>>()
            {
                DefaultValue = DefaultValue.Mock
            };


            var domainModel = CreateConfigurationItem();
            var converter = new ConfigurationItemModelConverter(mockRepository.Object, mockChangeProposalRepository.Object);
            var user = UserModels.GetValidUser();
            var viewModel = converter.ToViewModel(domainModel, user);

            Assert.AreEqual(domainModel.Id, viewModel.Id);
            Assert.AreEqual(domainModel.Abbreviation, viewModel.Abbreviation);
            Assert.AreEqual(domainModel.DocumentOwner.Id, viewModel.CustodianId);
            Assert.AreEqual(domainModel.Name, viewModel.Name);
            Assert.AreEqual(domainModel.Group.Id, viewModel.GroupId);
            string configurationItemTitleNameCountry = System.Convert.ToString(domainModel.Custodian.NatoRankTitle) + " " + domainModel.Custodian.FirstName + " " + domainModel.Custodian.LastName + ", " + domainModel.DocumentOwner.Abbreviation;
            Assert.AreEqual(configurationItemTitleNameCountry, viewModel.CustodianName);
        }

        /// <summary>
        /// Creates a domain model for use in tests
        /// </summary>
        private ConfigurationItem CreateConfigurationItem()
        {
            var documentOwner = new Nation("United Kingdom")
            {
                Abbreviation = "GBR",
                ShortAbbreviation = "GB"
            };
            var custodian = new User()
            {
                FirstName = "Foo",
                LastName = "Bar",
                Nationality = documentOwner,
                NatoRankTitle = NatoRankTitleModels.GetValidTitle(),
            };
            var ci = new ConfigurationItem(2, "STANAG 5511", "5511", documentOwner, custodian)
            {
                Abbreviation = "5511"
            };
            var group = new Group("TDL CaT");
            ci.Group = group;

            return ci;
        }

        /// <summary>
        /// Creates a configuration item
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        private ConfigurationItemEdition CreateConfigurationItemEdition(int id, string name)
        {
            var edition = new ConfigurationItemEdition(id, name);
            return edition;
        }
    }
}
