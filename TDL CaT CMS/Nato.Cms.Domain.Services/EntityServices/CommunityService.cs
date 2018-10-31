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
        /// Service for interaction with <see cref="Releasability"/> entities.
        /// </summary>
        private readonly IReleasabilityService _releasabilityService;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommunityService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="releasabilityService">Service for interaction with <see cref="Releasability"/> entities.</param>
        public CommunityService(
            UnitOfWork unitOfWork,
            IReleasabilityService releasabilityService)
            : base(unitOfWork)
        {
            _releasabilityService = releasabilityService
                ?? throw new ArgumentNullException(nameof(releasabilityService), "Cannot be null.");
        }

        /// <summary>
        /// Overriding the archive method to keep the none releasability updated.
        /// </summary>
        /// <param name="entityToArchive">The entity to archive or reinstate.</param>
        /// <param name="archive">Flag to set wehther the entity is being archived or reinstated.</param>
        public override void Archive(Community entityToArchive, bool archive = true)
        {
            base.Archive(entityToArchive, archive);

            if (archive == true)
            {
                _releasabilityService.UpdateNoneReleasabilityArchivedCommunity(entityToArchive);
            }
            else
            {
                _releasabilityService.UpdateNoneReleasabilityNewCommunity(entityToArchive);
            }
        }

        /// <summary>
        /// Overriding save method to save all new <see cref="Community"/>s to the None <see cref="Releasability"/>.
        /// </summary>
        /// <param name="entityToSave">The <see cref="Community"/> to save.</param>
        public override void Save(Community entityToSave)
        {
            base.Save(entityToSave);
            _releasabilityService.UpdateNoneReleasabilityNewCommunity(entityToSave);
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
