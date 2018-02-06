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
        /// Existing <see cref="ReleasabilityMembersViewModel"/> to populate the built one from.
        /// </summary>
        private ReleasabilityMembersViewModel _existingModel;

        /// <summary>
        /// New <see cref="ReleasabilityMembersViewModel"/> being built.
        /// </summary>
        private ReleasabilityMembersViewModel _modelBuilding;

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
        /// Sets an existing <see cref="ReleasabilityMembersViewModel"/> to populate the newly built one from.
        /// </summary>
        /// <param name="existingModel">Existing selections to base new model on.</param>
        /// <returns>Updated builder.</returns>
        public ReleasabilityMembersViewModelBuilder SetExistingModel(ReleasabilityMembersViewModel existingModel)
        {
            _existingModel = existingModel;
            return this;
        }

        /// <summary>
        /// Builds the <see cref="ReleasabilityMembersViewModel"/>.
        /// </summary>
        /// <returns>Built model.</returns>
        public ReleasabilityMembersViewModel Build()
        {
            Validate();

            _modelBuilding = new ReleasabilityMembersViewModel
            {
                CommunitiesList = GetCommunitiesList(),
                NationsList = GetNationsList()
            };

            SetExistingModelSelections();
            ForceRequiredSelections();

            return _modelBuilding;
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

            return nationsList;
        }

        /// <summary>
        /// Sets any existing selections from <see cref="_existingModel"/> on the new model.
        /// </summary>
        private void SetExistingModelSelections()
        {
            // Only set existing selections if an existing model was provided.
            if (_existingModel != null)
            {
                // Only set existing nation selections if there were previously existing selections.
                if (_existingModel.NationsList != null)
                {
                    foreach (var existingNationSelection in _existingModel.NationsList)
                    {
                        // Find selected nation in new models nation list.
                        var matchingNation = _modelBuilding
                            .NationsList
                            .SingleOrDefault(nation => nation.Id == existingNationSelection.Id);

                        // Only set the existing selection if it appears in the new models nation list.
                        if (matchingNation != null)
                        {
                            matchingNation.Checked = existingNationSelection.Checked;
                        }
                    }
                }

                // Only set existing community selections if there were previously existing selections.
                if (_existingModel.CommunitiesList != null)
                {
                    foreach (var existingCommunitySelection in _existingModel.CommunitiesList)
                    {
                        // Find selected community in new models community list.
                        var matchingCommunity = _modelBuilding
                            .CommunitiesList
                            .SingleOrDefault(community => community.Id == existingCommunitySelection.Id);

                        // Only set the existing selection if it appears in the new models communities list.
                        if (matchingCommunity != null)
                        {
                            matchingCommunity.Checked = existingCommunitySelection.Checked;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Force required options to be selected.
        /// </summary>
        private void ForceRequiredSelections()
        {
            // The NATO community is always included. Force selection here.
            _modelBuilding.CommunitiesList.Single(community => community.Id == NatoCommunityId).Forced = true;

            // The current users nationality is always included. Force selection here.
            _modelBuilding.NationsList.Single(nation => nation.Id == _editorUser.Nationality.Id).Forced = true;
        }
    }
}
