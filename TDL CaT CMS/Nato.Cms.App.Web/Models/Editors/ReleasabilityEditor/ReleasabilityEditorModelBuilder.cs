using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices;

namespace Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor
{
    /// <summary>
    /// Builder for <see cref="ReleasabilityEditorModel"/>.
    /// </summary>
    public class ReleasabilityEditorModelBuilder
    {
        /// <summary>
        /// Service to interact with <see cref="Releasability"/> entities.
        /// </summary>
        private readonly ReleasabilityService _releasabilityService;

        /// <summary>
        /// <see cref="User"/> that will be using the editor.
        /// </summary>
        private User _editorUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityEditorModelBuilder"/> class.
        /// </summary>
        /// <param name="releasabilityService">Service to interact with <see cref="Releasability"/> entities.</param>
        public ReleasabilityEditorModelBuilder(ReleasabilityService releasabilityService)
        {
            _releasabilityService = releasabilityService ?? throw new ArgumentNullException(nameof(releasabilityService));
        }

        /// <summary>
        /// Sets the <see cref="User"/> that will be using the editor.
        /// </summary>
        /// <param name="editorUser"><see cref="User"/> that will be using the editor.</param>
        /// <returns>Updated builder.</returns>
        public ReleasabilityEditorModelBuilder SetEditorUser(User editorUser)
        {
            _editorUser = editorUser;
            return this;
        }

        /// <summary>
        /// Builds a <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        /// <returns>Built <see cref="ReleasabilityEditorModel"/>.</returns>
        public ReleasabilityEditorModel Build()
        {
            Validate();

            var releasabilityOptions = GetSelectableReleasabilitiesForUser()
                .Select(releasability => new
                {
                    releasability.Id,
                    releasability.Name
                })
                .OrderBy(releasability => releasability.Name);

            return new ReleasabilityEditorModel
            {
                Releasabilities = new SelectList(
                    releasabilityOptions,
                    nameof(Releasability.Id),
                    nameof(Releasability.Name))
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
        /// Gets a list of releasabilities that the current user can choose from.
        /// </summary>
        /// <returns>List of releasabilities the user can choose.</returns>
        private IQueryable<Releasability> GetSelectableReleasabilitiesForUser()
        {
            return _releasabilityService
                .GetSelectableReleasabilities()
                .Where(releasability =>

                    // Check for users nationality in explicitly included nations.
                    releasability.Nations.Any(nation => nation.Id == _editorUser.Nationality.Id) ||

                    // Check for users nationality in nations included via a community.
                    releasability.Communities.Any(community => community.Nations.Any(communityNation => communityNation.Id == _editorUser.Nationality.Id)));
        }
    }
}
