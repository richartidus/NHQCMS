using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.Exceptions;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Services.CommunityServices
{
    /// <summary>
    /// Service for the interaction with a <see cref="CommunityService"/> entity.
    /// </summary>
    public class CommunityService
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Initializes a new instance of the <see cref="CommunityService"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public CommunityService(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork), "Unit Of Work cannot be null.");
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Saves a community object to the database.
        /// </summary>
        /// <param name="community">Community to save to the database.</param>
        public void SaveCommunity(Community community)
        {
            ValidateCommunityModel(community);
            _unitOfWork.GetRepository<Community>().Save(community);
        }

        /// <summary>
        /// Boolean value indicating whether a community with the name value exists within the database.
        /// </summary>
        /// <param name="communityToExclude">The community object to exclude from searching.</param>
        /// <returns>Boolean value indicating whether a name exists within the database.</returns>
        private bool NameExists(Community communityToExclude)
        {
            return _unitOfWork.GetRepository<Community>()
                .Get(community => community.Name.ToLower() == communityToExclude.Name.ToLower())
                .Where(community => community.Id != communityToExclude.Id)
                .Any();
        }

        /// <summary>
        /// Boolean value indicating whether a community with the abbreviation value exists within the database.
        /// </summary>
        /// <param name="communityToExclude">The community object to exclude from searching.</param>
        /// <returns>Boolean value indicating whether a community with the abbreviation exists within the database.</returns>
        private bool AbbreviationExists(Community communityToExclude)
        {
            return _unitOfWork.GetRepository<Community>()
                .Get(community => community.Abbreviation.ToLower() == communityToExclude.Abbreviation.ToLower())
                .Where(community => community.Id != communityToExclude.Id)
                .Any();
        }

        /// <summary>
        /// Validate that the community model does not contain values that are invalid.
        /// </summary>
        /// <param name="community">Domain model to validate.</param>
        private void ValidateCommunityModel(Community community)
        {
            var modelErrors = new Dictionary<string, string>();
            if (NameExists(community))
            {
                modelErrors.Add(nameof(community.Name), $"A Community with the name '{community.Name}' already exists.");
            }

            if (AbbreviationExists(community))
            {
                modelErrors.Add(nameof(community.Abbreviation), $"A Community with the abbreviation '{community.Abbreviation}' already exists.");
            }

            if (modelErrors.Any())
            {
                throw new ModelInvalidException(modelErrors);
            }
        }
    }
}
