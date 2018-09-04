using System;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.UpdateModal
{
    /// <summary>
    /// Builder for building a <see cref="UpdateRecordActionViewModel"/>.
    /// </summary>
    public class UpdateRecordActionViewModelBuilder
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
        private RecordAction _recordAction;

        /// <summary>
        /// The view model that is currently being built.
        /// </summary>
        private UpdateRecordActionViewModel _viewModelBuilding;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRecordActionViewModelBuilder"/> class.
        /// </summary>
        /// <param name="releasabilityEditorModelBuilder">Model builder to build a <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Model builder to build a <see cref="ClassificationEditorModel"/>.</param>
        /// <param name="currentUser">The current user.</param>
        public UpdateRecordActionViewModelBuilder(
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
        /// Method for building a <see cref="UpdateRecordActionViewModel"/>.
        /// </summary>
        /// <returns>A built view model.</returns>
        public UpdateRecordActionViewModel Build()
        {
            _viewModelBuilding = default(UpdateRecordActionViewModel);

            if (_recordAction == null)
            {
                _viewModelBuilding = new UpdateRecordActionViewModel();
            }
            else
            {
                _viewModelBuilding = new UpdateRecordActionViewModel(_recordAction);
            }

            BuildClassificationAndReleasabilityModels();

            return _viewModelBuilding;
        }

        /// <summary>
        /// Method for setting the <see cref="AgendaAction"/> to build the view model with.
        /// </summary>
        /// <param name="recordAction">The <see cref="RecordAction"/> to build the view model with.</param>
        /// <returns>This builder.</returns>
        public UpdateRecordActionViewModelBuilder WithRecordAction(RecordAction recordAction)
        {
            _recordAction = recordAction
                ?? throw new ArgumentNullException(nameof(recordAction), "Cannot be null");

            return this;
        }

        /// <summary>
        /// Method for building the Classification and Releasability Editor Models.
        /// </summary>
        private void BuildClassificationAndReleasabilityModels()
        {
            // Inherit the Meeting's Releasability if not set.
            var selectedReleasability = _recordAction.Releasability
                ?? _recordAction.Meeting.Releasability;
            _viewModelBuilding.Releasability = _releasabilityEditorModelBuilder
                .SetEditorUser(_currentUser)
                .SetSelectedReleasability(selectedReleasability)
                .Build();

            // Inherit the Meeting's Classification if not set.
            var selectedClassification = _recordAction.Classification
                ?? _recordAction.Meeting.Classification;
            _viewModelBuilding.Classification = _classificationEditorModelBuilder
                .SetSelectedClassification(selectedClassification.Id)
                .Build();
        }
    }
}
