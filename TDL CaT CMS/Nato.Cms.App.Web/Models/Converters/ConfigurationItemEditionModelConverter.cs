using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using System.Linq;

namespace Nato.Cms.App.Web.Models.Converters
{
    /// <summary>
    /// Responsible for converting configuration edition from domain to view model
    /// </summary>
    public class ConfigurationItemEditionModelConverter
    {
        /// <summary>
        /// Model converter for configuration item edition
        /// </summary>
        private ChangeProposalModelConverter m_changeProposalConverter =
            new ChangeProposalModelConverter();

        private GenericRepository<ChangeProposal> m_changeProposalRepository;

        public ConfigurationItemEditionModelConverter(
            GenericRepository<ChangeProposal> changeProposalRepository)
        {
            m_changeProposalRepository = changeProposalRepository;
        }

        /// <summary>
        /// Converts from domain model to view model
        /// </summary>
        /// <param name="edition">Domain model to convert</param>
        /// <returns>Converted view model</returns>
        public ConfigurationItemEditionViewModel ToViewModel(ConfigurationItemEdition edition)
        {
            var viewModel = new ConfigurationItemEditionViewModel()
            {
                Id = edition.Id,
                Name = edition.Name,
                ConfigurationItemId = edition.ConfigurationItem.Id
            };

			var changeProposals =
                m_changeProposalRepository.Get().Where(cp => cp.EditionIncorporatedIn?.Id == edition.Id);

			foreach (var changeProposal in changeProposals)
			{
                 viewModel.AssociatedChangeProposals.Add(m_changeProposalConverter.ToViewModel(changeProposal));
			}

			return viewModel;
        }
    }
}
