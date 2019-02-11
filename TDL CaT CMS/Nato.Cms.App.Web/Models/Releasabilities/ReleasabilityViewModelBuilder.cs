using System;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityMembersEditor;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Releasabilities
{
    /// <summary>
    /// Builder for constructing <see cref="ReleasabilityItemViewModel"/> entities.
    /// </summary>
    public class ReleasabilityViewModelBuilder
    {
        /// <summary>
        /// Builder to populate members.
        /// </summary>
        private readonly ReleasabilityMembersViewModelBuilder _releasabilityMembersViewModelBuilder;

        /// <summary>
        /// The releasability that the view model will be constructed with.
        /// </summary>
        private Releasability _releasability;

        /// <summary>
        /// Existing view model to base the new view model on.
        /// </summary>
        private ReleasabilityItemViewModel _existingModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityViewModelBuilder"/> class.
        /// </summary>
        /// <param name="releasabilityMembersViewModelBuilder">Builder to populate members.</param>
        public ReleasabilityViewModelBuilder(ReleasabilityMembersViewModelBuilder releasabilityMembersViewModelBuilder)
        {
            _releasabilityMembersViewModelBuilder = releasabilityMembersViewModelBuilder ?? throw new ArgumentNullException(nameof(releasabilityMembersViewModelBuilder));
        }

        /// <summary>
        /// Sets the domain model to create the view model from.
        /// </summary>
        /// <param name="releasability">Domain model to use.</param>
        /// <returns>The current builder object.</returns>
        public ReleasabilityViewModelBuilder WithDomainModel(Releasability releasability)
        {
            _releasability = releasability;
            return this;
        }

        /// <summary>
        /// Sets an existing view model to base the new view model on.
        /// </summary>
        /// <param name="existingModel">Existing model.</param>
        /// <returns>The current builder object.</returns>
        public ReleasabilityViewModelBuilder WithViewModel(ReleasabilityItemViewModel existingModel)
        {
            _existingModel = existingModel;
            return this;
        }

        /// <summary>
        /// Builds a new <see cref="ReleasabilityItemViewModel"/>.
        /// </summary>
        /// <returns>A new <see cref="ReleasabilityItemViewModel"/>.</returns>
        public ReleasabilityItemViewModel Build()
        {
            var releasabilitiesMembersViewModel = _releasabilityMembersViewModelBuilder
                .SetExistingReleasability(_releasability)
                .SetExistingModel(_existingModel?.Members)
                .SetForceEditorUsersNationality(false)
                .Build();

            return new ReleasabilityItemViewModel
            {
                Id = _releasability == null ? default(int) : _releasability.Id,
                Name = GetReleasabilityName(),
                Members = releasabilitiesMembersViewModel
            };
        }

        /// <summary>
        /// Gets the name to use for <see cref="ReleasabilityItemViewModel.Name"/>.
        /// </summary>
        /// <returns>Name to use.</returns>
        private string GetReleasabilityName()
        {
            var releasabilityName = string.Empty;

            if (_existingModel != null)
            {
                // The user provided a name, use it.
                releasabilityName = _existingModel.Name;
            }
            else if (_releasability != null)
            {
                // No user provided name, but we are using an existing releasability, so use it's name.
                releasabilityName = _releasability.Name;
            }

            return releasabilityName;
        }
    }
}