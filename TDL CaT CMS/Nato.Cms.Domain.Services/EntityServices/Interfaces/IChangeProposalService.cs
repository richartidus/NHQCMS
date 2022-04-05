using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.EntityServices.Interfaces
{

    /// <summary>
    /// Define interface for the ChangeProposalService.
    /// </summary>
    public interface IChangeProposalService
    {
        /// <summary>
        /// Get ChangeProposals associated with the specified Configuration Item Edition.
        /// </summary>
        /// <param name="editionId">The Id of the ConfigurationItemEdition to retrieve ChangeProposals for.</param>
        /// <returns>A list of associated ChangeProposals.</returns>
        List<ChangeProposal> GetChangeProposalsForEdition(int editionId);

        List<ChangeProposal> GetChangeProposalsForConfigurationItem(int configurationItemId);
    }
}
