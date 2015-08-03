using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Helpers
{
    public class ReleasabilityMembersHelper
    {
        private GenericRepository<Community> m_communityRepository;
        private GenericRepository<Nation> m_nationRepository; 

        public ReleasabilityMembersHelper(GenericRepository<Community> communityRepository,
            GenericRepository<Nation> nationRepository)
        {
            m_communityRepository = communityRepository;
            m_nationRepository = nationRepository;
        }

        public ReleasabilityMembersViewModel PopulateCommunityNations(ReleasabilityMembersViewModel viewModel)
        {
            viewModel.CommunitiesList = CommunitiesToCheckableList(m_communityRepository.Get().OrderBy(community => community.Name).ToList());
            viewModel.NationsList = NationsToCheckableList(m_nationRepository.Get().OrderBy(nation => nation.Name).ToList());

            return viewModel;
        }

        /// <summary>
        /// Convert passed communities to a list of CheckableListTableViewModel
        /// </summary>
        /// <param name="communities">The communities to convert</param>
        /// <returns>List of CheckableListTableViewModel for use in views</returns>
        private List<CheckableListTableViewModel> CommunitiesToCheckableList(List<Community> communities)
        {
            var checkableList = new List<CheckableListTableViewModel>();

            foreach (var community in communities)
            {
                checkableList.Add(new CheckableListTableViewModel
                {
                    Id = community.Id,
                    Label = community.Name,
                    Checked = false
                });
            }

            return checkableList;
        }

        /// <summary>
        /// Convert passed nations to a list of LinkedCheckableListTableViewModel
        /// </summary>
        /// <param name="nations">The nations to convert</param>
        /// <returns>List of LinkedCheckableListTableViewModel for use in views</returns>
        private List<LinkedCheckableListTableViewModel> NationsToCheckableList(List<Nation> nations)
        {
            var checkableList = new List<LinkedCheckableListTableViewModel>();

            foreach (var nation in nations)
            {
                checkableList.Add(new LinkedCheckableListTableViewModel
                {
                    Id = nation.Id,
                    LinkedId = nation.CommunityId,
                    Label = nation.Name,
                    Checked = false
                });
            }

            return checkableList;
        }

    }
}