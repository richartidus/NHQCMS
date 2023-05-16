using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using System.Collections.Generic;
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
                ConfigurationItemId = edition.ConfigurationItem.Id,
                CanAssociate = true,
                CanDelete = true
            };

            var changeProposals =
                m_changeProposalRepository.Get().Where(cp => cp.EditionIncorporatedIn?.Id == edition.Id);

            var changeProposalTypes = new[] { "SL-", "CO", "ML" };

            var changeProposalOrder = changeProposals.Select(cp => new ChangeProposalOrder() { Id = cp.Id, SortOrder = cp.DocumentNumber }).ToList();
            foreach (var changeProposalType in changeProposalTypes)
            {
                changeProposalOrder.Where(cp => cp.SortOrder.StartsWith(changeProposalType)).Select(cp => cp.SortOrder = cp.SortOrder.Substring(changeProposalType.Length)).ToList();
            }

            foreach (var changeProposal in changeProposals.Join(changeProposalOrder, cp => cp.Id, cpo => cpo.Id, (cp, cpo) => new { cp, cpo }).OrderBy(cpcpo => cpcpo.cpo.SortOrder).Select(cpcpo => cpcpo.cp))
            {
                viewModel.AssociatedChangeProposals.Add(m_changeProposalConverter.ToViewModel(changeProposal));
            }

            return viewModel;
        }

        public class ChangeProposalOrder
        {
            public int Id { get; set; }

            public string SortOrder { get; set; }
        }
    }
}
