using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Converters;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for model converter
    /// </summary>
    [TestClass]
    public class ConfigurationItemEditionModelConverter_Tests
    {
        [TestMethod]
        public void ConvertToConfigurationItemEditionViewModel_Test()
        {
            var documentOwner = new Nation("United Kingdom")
            {
                Abbreviation = "GBR",
                ShortAbbreviation = "GB"
            };
            var custodian = new Account()
            {
                User = new User()
                {
                    FirstName = "John",
                    LastName = "Smith",
                    Nationality = documentOwner
                }
            };
            var configurationItem = new ConfigurationItem("STANAG 5516", "5516", documentOwner, custodian);
            var edition = new ConfigurationItemEdition(1, "Edition 3");
            edition.ConfigurationItem = configurationItem;
            var converter = new ConfigurationItemEditionModelConverter();
            var viewModel = converter.ToViewModel(edition);

            Assert.AreEqual(edition.Id, viewModel.Id);
            Assert.AreEqual(edition.Name, viewModel.Name);
            Assert.AreEqual(edition.ConfigurationItem.Id, viewModel.ConfigurationItemId);
        }
    }
}
