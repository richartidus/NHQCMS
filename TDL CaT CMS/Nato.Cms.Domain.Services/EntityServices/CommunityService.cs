using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for the interaction with a <see cref="CommunityService"/> entity.
    /// </summary>
    public class CommunityService : BaseDbEntityService<Community>, ICommunityService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CommunityService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public CommunityService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Ensures that a <see cref="Community"/> is in a valid state to be committed to a data store.
        /// </summary>
        /// <param name="community">The <see cref="Community"/> to validate.</param>
        /// <param name="modelErrors">Model errors raised.</param>
        protected override void Validate(Community community, Dictionary<string, string> modelErrors)
        {
            if (NameExists(community))
            {
                modelErrors.Add(nameof(community.Name), $"The {nameof(community.Name)} '{community.Name}' already exists.");
            }

            if (AbbreviationExists(community))
            {
                modelErrors.Add(nameof(community.Abbreviation), $"The {nameof(community.Abbreviation)} '{community.Abbreviation}' already exists.");
            }
        }

        /// <summary>
        /// Checks if the <see cref="Community.Name"/> is unique within the data store.
        /// </summary>
        /// <param name="community"><see cref="Community"/> to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="Community.Name"/> value, false otherwise.</returns>
        private bool NameExists(Community community)
        {
            return Repository
                .Get(repoCommunity => repoCommunity.Id != community.Id, true)
                .Any(repoCommunity => string.Equals(repoCommunity.Name, community.Name, StringComparison.CurrentCultureIgnoreCase));
        }

        /// <summary>
        /// Checks if the <see cref="Community.Abbreviation"/> is unique within the data store.
        /// </summary>
        /// <param name="community"><see cref="Community"/> to check for.</param>
        /// <returns>True if there is already a usage of the <see cref="Community.Abbreviation"/> value, false otherwise.</returns>
        private bool AbbreviationExists(Community community)
        {
            return Repository
                .Get(repoCommunity => repoCommunity.Id != community.Id, true)
                .Any(repoCommunity => string.Equals(repoCommunity.Abbreviation, community.Abbreviation, StringComparison.CurrentCultureIgnoreCase));
        }
    }
}
