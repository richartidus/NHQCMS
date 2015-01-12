using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Converters;
using Nato.Cms.App.Web.Tests;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.Tests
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
            var mockRepository = new Mock<IConfigurationItemEditionRepository>() { DefaultValue = DefaultValue.Mock };

            var domainModel = CreateConfigurationItem();
            var converter = new ConfigurationItemModelConverter(mockRepository.Object);
            var viewModel = converter.ToViewModel(domainModel);

            Assert.AreEqual(domainModel.Id,viewModel.Id);
            Assert.AreEqual(domainModel.Abbreviation,viewModel.Abbreviation);
            Assert.AreEqual(domainModel.Custodian.Id,viewModel.CustodianId);
            Assert.AreEqual(domainModel.Name,viewModel.Name);
            Assert.AreEqual(domainModel.Group.Id, viewModel.GroupId);
            Assert.AreEqual(domainModel.Custodian.Name, viewModel.CustodianName);
        }

        /// <summary>
        /// Creates a domain model for use in tests
        /// </summary>
        private ConfigurationItem CreateConfigurationItem()
        {
            var custodian = new Nation("USA", 2);
            var ci = new ConfigurationItem(2, "STANAG 5511", "5511", custodian)
            {
                Abbreviation = "5511"
            };
            var group = new Group("TDL CaT");
            ci.SetGroup(group);
            ci.AddEdition(CreateConfigurationItemEdition(1,"Edition 3"));
            ci.AddEdition(CreateConfigurationItemEdition(2, "Edition 2"));
            ci.AddEdition(CreateConfigurationItemEdition(3, "Edition 1"));

            return ci;
        }

        /// <summary>
        /// Creates a configuration item 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        private ConfigurationItemEdition CreateConfigurationItemEdition(int id,string name)
        {
            var edition = new ConfigurationItemEdition(id,name);           
            return edition;
        }

         
    }
}
