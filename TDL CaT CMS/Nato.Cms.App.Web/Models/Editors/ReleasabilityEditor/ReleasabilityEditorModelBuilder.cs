using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityMembersEditor;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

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
        private readonly IReleasabilityService _releasabilityService;

        /// <summary>
        /// Service to interact with <see cref="ReleasabilityMembersViewModelBuilder"/> entities.
        /// </summary>
        private readonly ReleasabilityMembersViewModelBuilder _releasabilityMembersViewModelBuilder;

        /// <summary>
        /// <see cref="User"/> that will be using the editor.
        /// </summary>
        private User _editorUser;

        /// <summary>
        /// <see cref="Releasabilities"/> that the <see cref="_editorUser"/> can select from.
        /// </summary>
        private Dictionary<int, string> _selectableReleasabilities;

        /// <summary>
        /// <see cref="ReleasabilityEditorModel"/> to build.
        /// </summary>
        private ReleasabilityEditorModel _modelBuilding;

        /// <summary>
        /// <see cref="Releasability"/> that is currently selected.
        /// </summary>
        private Releasability _selectedReleasability;

        /// <summary>
        /// Initializes a new instance of the <see cref="ReleasabilityEditorModelBuilder"/> class.
        /// </summary>
        /// <param name="releasabilityService">Service to interact with <see cref="Releasability"/> entities.</param>
        /// <param name="releasabilityMembersViewModelBuilder">Builder for <see cref="ReleasabilityMembersViewModelBuilder"/>.</param>
        public ReleasabilityEditorModelBuilder(
            IReleasabilityService releasabilityService,
            ReleasabilityMembersViewModelBuilder releasabilityMembersViewModelBuilder)
        {
            _releasabilityService = releasabilityService ?? throw new ArgumentNullException(nameof(releasabilityService));
            _releasabilityMembersViewModelBuilder = releasabilityMembersViewModelBuilder ?? throw new ArgumentNullException(nameof(releasabilityMembersViewModelBuilder));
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
        /// Sets the model to build.
        /// </summary>
        /// <param name="modelBuilding">Model to build.</param>
        /// <returns>Updated builder.</returns>
        /// <remarks>If not called or set to null the builder will create a new model instead.</remarks>
        public ReleasabilityEditorModelBuilder SetModelBuilding(ReleasabilityEditorModel modelBuilding)
        {
            _modelBuilding = modelBuilding;
            return this;
        }

        /// <summary>
        /// Sets the <see cref="Releasability"/> that should be selected.
        /// </summary>
        /// <param name="selectedReleasability">Releasability to select by default.</param>
        /// <returns>Updated builder.</returns>
        public ReleasabilityEditorModelBuilder SetSelectedReleasability(Releasability selectedReleasability)
        {
            _selectedReleasability = selectedReleasability;
            return this;
        }

        /// <summary>
        /// Sets the <see cref="Releasability"/> that should be selected.
        /// </summary>
        /// <param name="id">The Id of the Releasability to select by default.</param>
        /// <returns>Updated builder.</returns>
        public ReleasabilityEditorModelBuilder SetSelectedReleasability(int id)
        {
            _selectedReleasability = _releasabilityService.Get(id);
            return this;
        }

        /// <summary>
        /// Builds a <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        /// <returns>Built <see cref="ReleasabilityEditorModel"/>.</returns>
        public ReleasabilityEditorModel Build()
        {
            Validate();

            ConfigureReleasabilityMembersViewModelBuilder();

            // If an existing model has not been set, create a new one and build against it.
            if (_modelBuilding == null)
            {
                _modelBuilding = new ReleasabilityEditorModel();
            }

            // Load data from DB.
            LoadSelectableReleasabilities();
            LoadSelectedReleasabilityFromModel();

            // Set properties on model.
            SetReleasabilityId();
            _modelBuilding.Releasabilities = GetReleasabilitiesSelectList();
            _modelBuilding.OriginatorsChoiceMembers = _releasabilityMembersViewModelBuilder.Build();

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
        /// Configures the builder used to populate <see cref="ReleasabilityEditorModel.OriginatorsChoiceMembers"/>.
        /// </summary>
        private void ConfigureReleasabilityMembersViewModelBuilder()
        {
            _releasabilityMembersViewModelBuilder
                .SetEditorUser(_editorUser)
                .SetExistingModel(_modelBuilding?.OriginatorsChoiceMembers)
                .SetExistingReleasability(_selectedReleasability);
        }

        /// <summary>
        /// Loads the selected <see cref="Releasability"/> from the model into <see cref="_selectedReleasability"/>.
        /// </summary>
        private void LoadSelectedReleasabilityFromModel()
        {
            // Only load from model if a releasability has been specified in the model.
            if (_modelBuilding.ReleasabilityId.HasValue)
            {
                // Only try to load the releasability if it exists and the user is allowed to select it.
                if (_selectableReleasabilities.ContainsKey(_modelBuilding.ReleasabilityId.Value))
                {
                    _selectedReleasability = _releasabilityService.Get(_modelBuilding.ReleasabilityId.Value);
                }
                else
                {
                    // The user has selected a non-selectable releasability, reset the selected releasability.
                    _modelBuilding.ReleasabilityId = null;
                    _modelBuilding.OriginatorsChoiceMembers = null;
                    _selectedReleasability = null;
                }
            }
        }

        /// <summary>
        /// Gets the <see cref="SelectList"/> to use for the releasability editor.
        /// </summary>
        /// <returns>Populated list of releasabilities.</returns>
        private SelectList GetReleasabilitiesSelectList()
        {
            // Get releasabilities user can choose from, then sort by name.
            var releasabilityOptions = _selectableReleasabilities
                .Select(releasability => new SelectListItem
                {
                    Value = releasability.Key.ToString(),
                    Text = releasability.Value
                })
                .ToList();

            // Add the Originators Choice option to the drop down so custom releasabilities can be chosen.
            releasabilityOptions.Add(new SelectListItem
            {
                Value = ReleasabilityService.OriginatorsChoiceId.ToString(),
                Text = "Originators Choice"
            });

            // Order results and convert to SelectList.
            return new SelectList(
                releasabilityOptions.OrderBy(option => option.Text),
                nameof(SelectListItem.Value),
                nameof(SelectListItem.Text));
        }

        /// <summary>
        /// Gets a list of releasabilities that the current user can choose from.
        /// </summary>
        private void LoadSelectableReleasabilities()
        {
            _selectableReleasabilities = _releasabilityService
                .GetSelectableReleasabilities()
                .Where(releasability =>

                    // Check for users nationality in explicitly included nations.
                    releasability.Nations.Any(nation => nation.Id == _editorUser.Nationality.Id) ||

                    // Check for users nationality in nations included via a community.
                    releasability.Communities.Any(community => community.Nations.Any(communityNation => communityNation.Id == _editorUser.Nationality.Id)))
                .Select(releasability => new { releasability.Id, releasability.Name }) // Select to only load required columns from DB.
                .ToDictionary(releasability => releasability.Id, releasability => releasability.Name);
        }

        /// <summary>
        /// Sets the <see cref="ReleasabilityEditorModel.ReleasabilityId"/> on the model.
        /// </summary>
        private void SetReleasabilityId()
        {
            if (_selectedReleasability != null && _selectedReleasability.OriginatorsChoice)
            {
                _modelBuilding.ReleasabilityId = ReleasabilityService.OriginatorsChoiceId;
            }
            else
            {
                _modelBuilding.ReleasabilityId = _selectedReleasability?.Id;
            }
        }
    }
}
