using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Models.Domain;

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
        private readonly GenericRepository<Community> m_communityRepository;

        /// <summary>
        /// Repository to use for accessing nations.
        /// </summary>
        private readonly GenericRepository<Nation> m_nationRepository;

        /// <summary>
        /// Creates a new helper using the passed data sources.
        /// </summary>
        /// <param name="communityRepository">Repository to use for community data.</param>
        /// <param name="nationRepository">Repository to use for nation data.</param>
        public ReleasabilityMembersHelper(GenericRepository<Community> communityRepository,
            GenericRepository<Nation> nationRepository)
        {
            m_communityRepository = communityRepository;
            m_nationRepository = nationRepository;
        }

        /// <summary>
        /// Populates the CommunitiesList and NationsList fields within a ReleasabilityMembersViewModel.
        /// </summary>
        /// <param name="viewModel">View model containing lists to populate.</param>
        /// <returns>Passed view model with properties filled.</returns>
        public ReleasabilityMembersViewModel PopulateCommunityNations(ReleasabilityMembersViewModel viewModel, Nation forcedNation)
        {
            var communities = m_communityRepository.Get()
                .OrderBy(community => community.Name)
                .ToList();
            viewModel.CommunitiesList = CheckableListTableHelpers.EntitiesToCheckableList(
                communities, community => community.Name);
            CheckableListTableHelpers.MarkListItemAsForcedFromDbItem(viewModel.CommunitiesList, m_communityRepository.GetNatoCommunity());

            var nations = m_nationRepository.Get()
                .OrderBy(nation => nation.Name)
                .ToList();
            viewModel.NationsList = CheckableListTableHelpers.EntitiesToLinkedCheckableList(
                nations,
                nation => nation.Name,
                nation => nation.Community);
            CheckableListTableHelpers.MarkListItemAsForcedFromDbItem(viewModel.NationsList, forcedNation);

            return viewModel;
        }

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

        public void AddCheckedCommunitiesToReleasability(Releasability releasability,
            List<CheckableListTableViewModel> communitiesViewModel)
        {
            foreach (var community in communitiesViewModel)
            {
                if (community.Checked)
                {
                    var communityObject = m_communityRepository.Get(community.Id);
                    releasability.Communities.Add(communityObject);
                }
            }
        }

        public void AddCheckedNationsToReleasability(Releasability releasability,
            List<LinkedCheckableListTableViewModel> nationsViewModel)
        {
            foreach (var nation in nationsViewModel)
            {
                if (nation.Checked)
                {
                    var nationObject = m_nationRepository.Get(nation.Id);
                    releasability.Nations.Add(nationObject);
                }
            }
        }
    }
}
