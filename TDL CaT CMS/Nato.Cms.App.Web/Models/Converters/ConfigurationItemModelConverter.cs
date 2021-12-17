using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;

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
        /// <param name="currentUser">Current user to convert from</param>
        /// <returns>The converted view model</returns>
        public ConfigurationItemViewModel ToViewModel(ConfigurationItem domainModel, User currentUser)
        {
            var viewModel = new ConfigurationItemViewModel()
            {
                Id = domainModel.Id,
                Name = domainModel.Name,
                Abbreviation = domainModel.Abbreviation,
                CustodianId = domainModel.DocumentOwner.Id,
                GroupId = domainModel.Group.Id,
                CustodianName = (new NatoWorkingStructureAccount(domainModel.DocumentOwner, domainModel.Custodian)).TitleNameAndCountry,
                CanCreateNew = true,
                IsCurrentUserSuperUserOrNatoSupportStaff = currentUser.SuperUser || currentUser.IsNatoSupportStaff()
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
