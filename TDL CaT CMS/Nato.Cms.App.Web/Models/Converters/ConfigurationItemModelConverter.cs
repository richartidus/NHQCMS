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
            string ConfigurationItemtitleNameAndCountry = string.Empty;

            if ( currentUser != null)
            {
                ConfigurationItemtitleNameAndCountry = (currentUser.NatoRankTitle?.Name ?? string.Empty).Trim();

                ConfigurationItemtitleNameAndCountry = (ConfigurationItemtitleNameAndCountry + " " + (currentUser.FirstName ?? string.Empty).Trim()).Trim();
                ConfigurationItemtitleNameAndCountry = (ConfigurationItemtitleNameAndCountry + " " + (currentUser.LastName ?? string.Empty).Trim()).Trim();

                if (ConfigurationItemtitleNameAndCountry != string.Empty)
                {
                    if ((currentUser.Nationality?.Abbreviation ?? string.Empty).Trim() != string.Empty)
                    {
                        ConfigurationItemtitleNameAndCountry += $", {currentUser.Nationality.Abbreviation.Trim()}";
                    }
                    else if ((currentUser.Nationality?.Name ?? string.Empty).Trim() != string.Empty)
                    {
                        ConfigurationItemtitleNameAndCountry += $", {currentUser.Nationality.Name.Trim()}";
                    }
                }
            }

            var viewModel = new ConfigurationItemViewModel()
            {
                Id = domainModel.Id,
                Name = domainModel.Name,
                Abbreviation = domainModel.Abbreviation,
                CustodianId = domainModel.DocumentOwner.Id,
                GroupId = domainModel.Group.Id,
                CustodianName = ConfigurationItemtitleNameAndCountry,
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
