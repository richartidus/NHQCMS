using Nato.Cms.Data.Repositories;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models.Converters
{
    /// <summary>
    /// Converts configuration items between domain and view models
    /// </summary>
    public class ConfigurationItemModelConverter
    {
        /// <summary>
        /// Model converter for configuration item edition 
        /// </summary>
        private ConfigurationItemEditionModelConverter m_configurationItemEditionConverter = new ConfigurationItemEditionModelConverter();

        private IConfigurationItemEditionRepository m_configurationItemEditionRepository;

        public ConfigurationItemModelConverter(IConfigurationItemEditionRepository configurationItemEditionRepository)
        {
            m_configurationItemEditionRepository = configurationItemEditionRepository;
        }

        /// <summary>
        /// Converts from the domain model to the view model
        /// </summary>
        /// <param name="domainModel">Domain model to convert from</param>
        /// <returns>The converted view model</returns>
        public ConfigurationItemViewModel ToViewModel(ConfigurationItem domainModel)
        {
             var viewModel = new ConfigurationItemViewModel()
             {
                 Id = domainModel.Id,
                 Name = domainModel.Name,
                 Abbreviation = domainModel.Abbreviation,
                 CustodianId = domainModel.Custodian.Id,
                 GroupId = domainModel.Group.Id,
                 CustodianName = domainModel.Custodian.Name
             };

             var configurationItemEditions = m_configurationItemEditionRepository.Get().Where(cie => cie.ConfigurationItemId == domainModel.Id);

             foreach (var edition in configurationItemEditions)
                 viewModel.Editions.Add(m_configurationItemEditionConverter.ToViewModel(edition));

             return viewModel;     
        }
    }
}