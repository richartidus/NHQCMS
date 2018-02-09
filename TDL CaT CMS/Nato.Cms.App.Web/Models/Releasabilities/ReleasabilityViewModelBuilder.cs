using System;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityMembersEditor;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Releasabilities
{
    /// <summary>
    /// Builder for constructing <see cref="ReleasabilityViewModel"/> entities.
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
        /// Builds a new <see cref="ReleasabilityViewModel"/>.
        /// </summary>
        /// <returns>A new <see cref="ReleasabilityViewModel"/>.</returns>
        public ReleasabilityViewModel Build()
        {
            var releasabilitiesMembersViewModel = _releasabilityMembersViewModelBuilder
                .SetExistingReleasability(_releasability)
                .SetForceEditorUsersNationality(false)
                .Build();

            return new ReleasabilityViewModel
            {
                Id = _releasability == null ? default(int) : _releasability.Id,
                Name = _releasability == null ? string.Empty : _releasability.Name,
                Members = releasabilitiesMembersViewModel
            };
        }
    }
}