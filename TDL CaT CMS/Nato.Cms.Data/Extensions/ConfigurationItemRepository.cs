using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    public static class ConfigurationItemRepository
    {
        public static IEnumerable<ConfigurationItem> GetAvailableConfigurationItemsForMultiDocumentGroup(
            this GenericRepository<ConfigurationItem> repository, MultiDocumentGroup documentGroup)
        {
            var existingConfigurationItems =
                documentGroup.ChangeProposals.Select(changeProposal => changeProposal.ConfigurationItem);

            return repository.Get().Except(existingConfigurationItems);
        }
    }
}
