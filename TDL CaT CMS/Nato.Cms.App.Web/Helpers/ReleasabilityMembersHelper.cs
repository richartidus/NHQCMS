using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;

namespace Nato.Cms.App.Web.Helpers
{
    /// <summary>
    /// Helper methods for use working with members in a releasability.
    /// </summary>
    public class ReleasabilityMembersHelper
    {
        /// <summary>
        /// Repository to use for accessing communities.
        /// </summary>
        private readonly GenericRepository<Community> _communityRepository;

        /// <summary>
        /// Repository to use for accessing nations.
        /// </summary>
        private readonly GenericRepository<Nation> _nationRepository;

        /// <summary>
        /// Repository to use when working with <see cref="Releasability"/> entities.
        /// </summary>
        private readonly GenericRepository<Releasability> _releasabilityRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityMembersHelper"/> class.
        /// </summary>
        /// <param name="unitOfWork"><see cref="UnitOfWork"/> to use for repository access.</param>
        public ReleasabilityMembersHelper(UnitOfWork unitOfWork)
        {
            _communityRepository = unitOfWork.GetRepository<Community>();
            _nationRepository = unitOfWork.GetRepository<Nation>();
            _releasabilityRepository = unitOfWork.GetRepository<Releasability>();
        }

        /// <summary>
        /// Populates the CommunitiesList and NationsList fields within a ReleasabilityMembersViewModel.
        /// </summary>
        /// <param name="viewModel">View model containing lists to populate.</param>
        /// <param name="forcedCommunity">The community to force, if any.</param>
        /// <param name="forcedNation">The nation to force, if any.</param>
        /// <returns>Passed view model with properties filled.</returns>
        public ReleasabilityMembersViewModel PopulateCommunityNations(
            ReleasabilityMembersViewModel viewModel,
            Community forcedCommunity = null,
            Nation forcedNation = null)
        {
            viewModel.CommunitiesList = GetCommunitiesList();
            viewModel.NationsList = GetNationsList();

            if (forcedCommunity != null)
            {
                CheckableListTableHelpers.MarkListItemAsForcedFromDbItem(viewModel.CommunitiesList, forcedCommunity);
            }

            if (forcedNation != null)
            {
                CheckableListTableHelpers.MarkListItemAsForcedFromDbItem(viewModel.NationsList, forcedNation);
            }

            return viewModel;
        }

        /// <summary>
        /// Populates the <see cref="ReleasabilityMembersViewModel.CommunitiesList"/> and <see cref="GetNationsList"/>
        /// from an existing <see cref="Releasability"/>.
        /// </summary>
        /// <param name="releasability">Releasability to construct view model from.</param>
        /// <param name="forcedCommunity">The community to force, if any.</param>
        /// <param name="forcedNation">The nation to force, if any.</param>
        /// <returns>View model with properties filled.</returns>
        public ReleasabilityMembersViewModel PopulateCommunityNations(
            Releasability releasability,
            Community forcedCommunity = null,
            Nation forcedNation = null)
        {
            var viewModel = PopulateCommunityNations(new ReleasabilityMembersViewModel(), forcedCommunity, forcedNation);

            AddReleasabilityCommunitiesToViewModel(releasability, viewModel.CommunitiesList);
            AddReleasabilityNationsToViewModel(releasability, viewModel.NationsList);

            return viewModel;
        }

        /// <summary>
        /// Converts a ReleasabilityMembersViewModel to an originators choice Releasability.
        /// </summary>
        /// <param name="viewModel">The members to convert to a generated originators choice releasability.</param>
        /// <returns>The generated originators choice releasability.</returns>
        public Releasability ReleasabilityMembersViewModelToOriginatorsChoiceReleasability(
            ReleasabilityMembersViewModel viewModel)
        {
            var releasabilityName = string.Format("Originators Choice - {0}", Guid.NewGuid());
            var releasability = new Releasability(releasabilityName)
            {
                OriginatorsChoice = true
            };

            AddCheckedCommunitiesToReleasability(releasability, viewModel.CommunitiesList);
            AddCheckedNationsToReleasability(releasability, viewModel.NationsList);

            return releasability;
        }

        /// <summary>
        /// Iterates over a list of communities and adds the checked ones to a releasability.
        /// </summary>
        /// <param name="releasability">The releasability to add communities to.</param>
        /// <param name="communitiesViewModel">The view model containing the communities to add to the releasability.</param>
        public void AddCheckedCommunitiesToReleasability(
            Releasability releasability,
            List<CheckableListTableViewModel> communitiesViewModel)
        {
            foreach (var community in communitiesViewModel)
            {
                if (community.Checked)
                {
                    var communityObject = _communityRepository.Get(community.Id);
                    releasability.Communities.Add(communityObject);
                }
            }
        }

        /// <summary>
        /// Iterates over a list of nations and adds the checked ones to a releasability.
        /// </summary>
        /// <param name="releasability">The releasability to add nations to.</param>
        /// <param name="nationsViewModel">The view model containing the nations to add to the releasability.</param>
        public void AddCheckedNationsToReleasability(
            Releasability releasability,
            List<LinkedCheckableListTableViewModel> nationsViewModel)
        {
            foreach (var nation in nationsViewModel)
            {
                if (nation.Checked)
                {
                    var nationObject = _nationRepository.Get(nation.Id);
                    if (!NationIsIncludedViaCommunity(releasability.Communities, nationObject))
                    {
                        releasability.Nations.Add(nationObject);
                    }
                }
            }
        }

        /// <summary>
        /// Determines the <see cref="Releasability"/> to use based on an id and model.
        /// </summary>
        /// <param name="releasabilityId">Data store ID of the selected releasability.</param>
        /// <param name="members">
        /// View model of <see cref="Community"/> and <see cref="Nation"/> entities that were selected.
        /// </param>
        /// <returns>The releasability for the passed model. See remarks.</returns>
        /// <remarks>
        /// If Originators Choice is selected this method creates and returns a generated releasability containing the
        /// selected communities and nations. If Originators Choice is not selected, the selected releasability is
        /// returned.
        /// </remarks>
        public Releasability DetermineReleasabilityFromViewModel(int releasabilityId, ReleasabilityMembersViewModel members)
        {
            var releasability = default(Releasability);

            // Check if the provided releasability was Originators Choice. If it was create and use a generated
            // Originators Choice releasability instead.
            if (releasabilityId == ReleasabilityHelper.OriginatorsChoiceId)
            {
                var generatedOriginatorsChoiceReleasability =
                    ReleasabilityMembersViewModelToOriginatorsChoiceReleasability(members);
                _releasabilityRepository.Save(generatedOriginatorsChoiceReleasability);
                releasability = generatedOriginatorsChoiceReleasability;
            }
            else
            {
                // Get the provided releasability from the DB.
                releasability = _releasabilityRepository.Get(releasabilityId);
            }

            return releasability;
        }

        /// <summary>
        /// Checks if a nation is included in any of the passed communities.
        /// </summary>
        /// <param name="communities">List of communities to look for a nation within.</param>
        /// <param name="nation">The nation to look for.</param>
        /// <returns>True if the nation is included within one of the passed communities, false otherwise.</returns>
        private static bool NationIsIncludedViaCommunity(IEnumerable<Community> communities, Nation nation)
        {
            return communities.Any(community => community.Nations.Contains(nation));
        }

        /// <summary>
        /// Retrieve the <see cref="Community"/> list for the view model.
        /// </summary>
        /// <returns><see cref="Community"/> list for the view model.</returns>
        private List<CheckableListTableViewModel> GetCommunitiesList()
        {
            var communities = _communityRepository.Get()
               .OrderBy(community => community.Name)
               .ToList();

            return CheckableListTableHelpers.EntitiesToCheckableList(
                communities,
                community => community.Name);
        }

        /// <summary>
        /// Add the <see cref="Community"/> entities from a <see cref="Releasability"/> to the provided view model.
        /// </summary>
        /// <param name="releasability">Releasability to retrieve <see cref="Community"/> entities from.</param>
        /// <param name="communitiesViewModel">View model to modify.</param>
        private void AddReleasabilityCommunitiesToViewModel(Releasability releasability, List<CheckableListTableViewModel> communitiesViewModel)
        {
            foreach (var viewModel in communitiesViewModel)
            {
                if (releasability.Communities.Any(community => community.Id == viewModel.Id))
                {
                    viewModel.Checked = true;
                }
            }
        }

        /// <summary>
        /// Add the <see cref="Nation"/> entities from a <see cref="Releasability"/> to the provided view model.
        /// </summary>
        /// <param name="releasability">Releasability to retrieve <see cref="Nation"/> entities from.</param>
        /// <param name="nationsViewModel">View model to modify.</param>
        private void AddReleasabilityNationsToViewModel(Releasability releasability, List<LinkedCheckableListTableViewModel> nationsViewModel)
        {
            foreach (var viewModel in nationsViewModel)
            {
                if (releasability.Nations.Any(nation => nation.Id == viewModel.Id))
                {
                    viewModel.Checked = true;
                }
            }
        }

        /// <summary>
        /// Retrieve the <see cref="Nation"/> list for the view model.
        /// </summary>
        /// <returns><see cref="Nation"/> list for the view model.</returns>
        private List<LinkedCheckableListTableViewModel> GetNationsList()
        {
            var nations = _nationRepository.Get()
                .OrderBy(nation => nation.Name)
                .ToList();

            return CheckableListTableHelpers.EntitiesToLinkedCheckableList(
                nations,
                nation => nation.Name,
                nation => nation.Communities.Select(community => community.Id));
        }
    }
}
