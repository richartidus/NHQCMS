using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.DistributionLists;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.EntityServices.DistributionLists
{
    /// <summary>
    /// Service for working with <see cref="DistributionList"/> entities.
    /// </summary>
    public class DistributionListService : BaseDbEntityService<DistributionList>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DistributionListService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public DistributionListService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Validate that the entity is in a state that is valid.
        /// </summary>
        /// <param name="distributionList">Entity to validate.</param>
        /// <param name="modelErrors">Model errors to add to if the <see cref="DistributionList"/> is invalid.</param>
        protected override void Validate(DistributionList distributionList, Dictionary<string, string> modelErrors)
        {
            if (NameExists(distributionList))
            {
                modelErrors.Add(nameof(distributionList.Name), $"The {nameof(distributionList.Name)} '{distributionList.Name}' already exists.");
            }
        }

        /// <summary>
        /// Checks if the <see cref="DistributionList.Name"/> is unique within the data store.
        /// </summary>
        /// <param name="distributionList"><see cref="DistributionList"/> to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="DistributionList.Name"/> value, false otherwise.</returns>
        private bool NameExists(DistributionList distributionList)
        {
            return Repository
                .Get(list => list.Id != distributionList.Id, true)
                .Any(list => string.Equals(list.Name, distributionList.Name, StringComparison.CurrentCultureIgnoreCase));
        }
    }
}
