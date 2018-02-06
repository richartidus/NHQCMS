using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;

namespace Nato.Cms.App.Web.Models.Editors.ReleasabilityMembersEditor
{
    /// <summary>
    /// Builder for <see cref="ReleasabilityMembersViewModel"/>.
    /// </summary>
    public class ReleasabilityMembersViewModelBuilder
    {
        /// <summary>
        /// Database ID of the "North Atlantic Treaty Organisation" community.
        /// </summary>
        private const int NatoCommunityId = 1;

        /// <summary>
        /// Service to use for <see cref="Community"/> entities.
        /// </summary>
        private readonly CommunityService _communityService;

        /// <summary>
        /// Service to use for <see cref="Nation"/> entities.
        /// </summary>
        private readonly NationService _nationService;

        /// <summary>
        /// <see cref="User"/> that will be using the editor.
        /// </summary>
        private User _editorUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityMembersViewModelBuilder"/> class.
        /// </summary>
        /// <param name="communityService">Service to use for <see cref="Community"/> entities.</param>
        /// <param name="nationService">Service to use for <see cref="Nation"/> entities.</param>
        public ReleasabilityMembersViewModelBuilder(CommunityService communityService, NationService nationService)
        {
            _communityService = communityService ?? throw new ArgumentNullException(nameof(communityService));
            _nationService = nationService ?? throw new ArgumentNullException(nameof(nationService));
        }

        /// <summary>
        /// Sets the <see cref="User"/> that will be using the editor.
        /// </summary>
        /// <param name="editorUser"><see cref="User"/> that will be using the editor.</param>
        /// <returns>Updated builder.</returns>
        public ReleasabilityMembersViewModelBuilder SetEditorUser(User editorUser)
        {
            _editorUser = editorUser;
            return this;
        }

        /// <summary>
        /// Builds the <see cref="ReleasabilityMembersViewModel"/>.
        /// </summary>
        /// <returns>Built model.</returns>
        public ReleasabilityMembersViewModel Build()
        {
            Validate();

            return new ReleasabilityMembersViewModel
            {
                CommunitiesList = GetCommunitiesList(),
                NationsList = GetNationsList()
            };
        }

        /// <summary>
        /// Validates that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_editorUser == null)
            {
                throw new BuilderException($"{nameof(SetEditorUser)} not called or set to null.", nameof(SetEditorUser));
            }
        }

        /// <summary>
        /// Gets the list of communities.
        /// </summary>
        /// <returns>Modifiable <see cref="List{CheckableListTableViewModel}"/> of communities.</returns>
        private List<CheckableListTableViewModel> GetCommunitiesList()
        {
            var communitiesList = _communityService
                .GetAll()
                .Select(community => new CheckableListTableViewModel
                {
                    Id = community.Id,
                    Label = community.Name
                })
                .OrderBy(community => community.Label)
                .ToList();

            // The NATO community is always included. Force selection here.
            communitiesList.Single(community => community.Id == NatoCommunityId).Forced = true;

            return communitiesList;
        }

        /// <summary>
        /// Gets the list of nations.
        /// </summary>
        /// <returns>Modifiable <see cref="List{LinkedCheckableListTableViewModel}"/> of nations.</returns>
        private List<LinkedCheckableListTableViewModel> GetNationsList()
        {
            var nationsList = _nationService
                .GetAll()
                .Select(nation => new LinkedCheckableListTableViewModel
                {
                    Id = nation.Id,
                    Label = nation.Name,

                    // Get IDs of active communities the nation is associated with.
                    // Used to determine if a nation is implicitly included via a community.
                    LinkedIds = nation.Communities.Where(community => community.Archived == false).Select(community => community.Id)
                })
                .OrderBy(nation => nation.Label)
                .ToList();

            // The current users nationality is always included. Force selection here.
            nationsList.Single(nation => nation.Id == _editorUser.Nationality.Id).Forced = true;

            return nationsList;
        }
    }
}
