using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interacting with the ChangeProposal table.
    /// </summary>
    public class ChangeProposalService : BaseDbEntityService<ChangeProposal>, IChangeProposalService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ChangeProposalService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for access to database.</param>
        public ChangeProposalService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }


        /// <summary>
        /// Return a list of ChangeProposals that are associated with the specified ConfigurationItemEdition.
        /// </summary>
        /// <param name="editionId">The Id of the ConfigurationItemEdition we want to get associated ChangeProposals for.</param>
        /// <returns>A list of associated ChangeProposals.</returns>
        public List<ChangeProposal> GetChangeProposalsForEdition(int editionId)
        {
            return Repository
                .UnderlyingDbSet(true)
                .Where(changeProposal => changeProposal.EditionIncorporatedIn.Id == editionId)
                .ToList();
        }

        // Return a list of ChangeProposals that are valid options for the specified ConfigurationItem.
        public List<ChangeProposal> GetChangeProposalsForConfigurationItem(int configurationItemId)
        {
            return Repository
                .UnderlyingDbSet(true)
                .Where(changeProposal => changeProposal.ConfigurationItem.Id == configurationItemId)
                .ToList();
        }
    }
}
