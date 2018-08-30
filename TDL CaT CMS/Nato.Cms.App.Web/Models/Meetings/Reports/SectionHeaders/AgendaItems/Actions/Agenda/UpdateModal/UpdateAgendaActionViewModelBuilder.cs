using System;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Agenda.UpdateModal
{
    /// <summary>
    /// Builder for building a <see cref="UpdateAgendaActionViewModel"/>.
    /// </summary>
    public class UpdateAgendaActionViewModelBuilder
    {
        /// <summary>
        /// Model builder to build a <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        private readonly ReleasabilityEditorModelBuilder _releasabilityEditorModelBuilder;

        /// <summary>
        /// Model builder to build a <see cref="ClassificationEditorModel"/>.
        /// </summary>
        private readonly ClassificationEditorModelBuilder _classificationEditorModelBuilder;

        /// <summary>
        /// The <see cref="AgendaAction"/> to build the view model with.
        /// </summary>
        private AgendaAction _agendaAction;

        /// <summary>
        /// The view model that is currently being built.
        /// </summary>
        private UpdateAgendaActionViewModel _viewModelBuilding;

        /// <summary>
        /// The classification to set as the preselected classification.
        /// </summary>
        private Classification _preselectedClassification;

        /// <summary>
        /// The releasability to set as the preselected releasability.
        /// </summary>
        private Releasability _preselectedReleasability;

        /// <summary>
        /// The current user.
        /// </summary>
        private User _currentUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAgendaActionViewModelBuilder"/> class.
        /// </summary>
        /// <param name="releasabilityEditorModelBuilder">Model builder to build a <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Model builder to build a <see cref="ClassificationEditorModel"/>.</param>
        /// <param name="currentUser">The current user.</param>
        public UpdateAgendaActionViewModelBuilder(
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder,
            User currentUser)
        {
            _releasabilityEditorModelBuilder = releasabilityEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(releasabilityEditorModelBuilder), "Cannot be null.");
            _classificationEditorModelBuilder = classificationEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(classificationEditorModelBuilder), "Cannot be null.");
            _currentUser = currentUser
                ?? throw new ArgumentNullException(nameof(currentUser), "Cannot be null.");
        }

        /// <summary>
        /// Method for building a <see cref="UpdateAgendaActionViewModel"/>.
        /// </summary>
        /// <returns>A built view model.</returns>
        public UpdateAgendaActionViewModel Build()
        {
            _viewModelBuilding = default(UpdateAgendaActionViewModel);

            if (_agendaAction == null)
            {
                _viewModelBuilding = new UpdateAgendaActionViewModel();
            }
            else
            {
                _viewModelBuilding = new UpdateAgendaActionViewModel(_agendaAction);
            }

            BuildClassificationAndReleasabilityModels();

            if (_agendaAction?.Classification == null
                && _agendaAction?.Releasability == null)
            {
                _viewModelBuilding.UseMeetingsSecurityClassification = true;
            }
            else
            {
                _viewModelBuilding.UseMeetingsSecurityClassification = false;
            }

            return _viewModelBuilding;
        }

        /// <summary>
        /// Method for setting the <see cref="AgendaAction"/> to build the view model with.
        /// </summary>
        /// <param name="agendaAction">The <see cref="AgendaAction"/> to build the view model with.</param>
        /// <returns>This builder.</returns>
        public UpdateAgendaActionViewModelBuilder WithAgendaAction(AgendaAction agendaAction)
        {
            _agendaAction = agendaAction
                ?? throw new ArgumentNullException(nameof(agendaAction), "Cannot be null");

            return this;
        }

        /// <summary>
        /// Method for setting the selected Releasability.
        /// </summary>
        /// <param name="releasability">The releasability to set as the preselected releasability.</param>
        /// <returns>This builder.</returns>
        public UpdateAgendaActionViewModelBuilder SetSelectedReleasability(Releasability releasability)
        {
            _preselectedReleasability = releasability
                ?? throw new ArgumentNullException(nameof(releasability), "Cannot be null");

            return this;
        }

        /// <summary>
        /// Method for setting the selected Classification.
        /// </summary>
        /// <param name="classification">The classification to set as the preselected classification.</param>
        /// <returns>This builder.</returns>
        public UpdateAgendaActionViewModelBuilder SetSelectedClassification(Classification classification)
        {
            _preselectedClassification = classification
                ?? throw new ArgumentNullException(nameof(classification), "Cannot be null");

            return this;
        }

        /// <summary>
        /// Method for building the Classification and Releasability Editor Models.
        /// </summary>
        private void BuildClassificationAndReleasabilityModels()
        {
            if (_preselectedReleasability != null)
            {
                _viewModelBuilding.Releasability = _releasabilityEditorModelBuilder
                    .SetEditorUser(_currentUser)
                    .SetSelectedReleasability(_preselectedReleasability)
                    .Build();
            }
            else
            {
                _viewModelBuilding.Releasability = _releasabilityEditorModelBuilder
                    .SetEditorUser(_currentUser)
                    .Build();
            }

            if (_preselectedClassification != null)
            {
                _viewModelBuilding.Classification = _classificationEditorModelBuilder
                    .SetSelectedClassification(_preselectedClassification.Id)
                    .Build();
            }
            else
            {
                _viewModelBuilding.Classification = _classificationEditorModelBuilder
                    .Build();
            }
        }
    }
}