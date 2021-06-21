using System.Linq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Models;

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
        private ConfigurationItemEditionModelConverter m_configurationItemEditionConverter =
            new ConfigurationItemEditionModelConverter();

        private GenericRepository<ConfigurationItemEdition> m_configurationItemEditionRepository;

        public ConfigurationItemModelConverter(
            GenericRepository<ConfigurationItemEdition> configurationItemEditionRepository)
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
                CustodianId = domainModel.CustodianUser.Id,
                GroupId = domainModel.Group.Id,
                CustodianName = domainModel.CustodianUser.FullName
            };

            var configurationItemEditions =
                m_configurationItemEditionRepository.Get().Where(cie => cie.ConfigurationItem.Id == domainModel.Id);

            foreach (var edition in configurationItemEditions)
            {
                viewModel.Editions.Add(m_configurationItemEditionConverter.ToViewModel(edition));
            }

            return viewModel;
        }
    }
}
