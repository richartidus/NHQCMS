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
        /// The current user.
        /// </summary>
        private readonly User _currentUser;

        /// <summary>
        /// The <see cref="AgendaAction"/> to build the view model with.
        /// </summary>
        private AgendaAction _agendaAction;

        /// <summary>
        /// The view model that is currently being built.
        /// </summary>
        private UpdateAgendaActionViewModel _viewModelBuilding;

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
        /// Method for building the Classification and Releasability Editor Models.
        /// </summary>
        private void BuildClassificationAndReleasabilityModels()
        {
            // Inherit the Meeting's Releasability if not set.
            var selectedReleasability = _agendaAction.Releasability
                ?? _agendaAction.Meeting.Releasability;
            _viewModelBuilding.Releasability = _releasabilityEditorModelBuilder
                .SetEditorUser(_currentUser)
                .SetSelectedReleasability(selectedReleasability)
                .Build();

            // Inherit the Meeting's Classification if not set.
            var selectedClassification = _agendaAction.Classification
                ?? _agendaAction.Meeting.Classification;
            _viewModelBuilding.Classification = _classificationEditorModelBuilder
                .SetSelectedClassification(selectedClassification.Id)
                .Build();
        }
    }
}
