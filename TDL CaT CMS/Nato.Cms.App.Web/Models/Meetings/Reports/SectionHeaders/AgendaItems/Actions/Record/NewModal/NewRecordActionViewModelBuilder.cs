using System;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.Actions.Record.NewModal
{
    /// <summary>
    /// Builder for building a <see cref="NewRecordActionViewModel"/>.
    /// </summary>
    public class NewRecordActionViewModelBuilder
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
        /// The <see cref="RecordAgendaItem"/> to build the view model with.
        /// </summary>
        private RecordAgendaItem _recordAgendaItem;

        /// <summary>
        /// The view model that is currently being built.
        /// </summary>
        private NewRecordActionViewModel _viewModelBuilding;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewRecordActionViewModelBuilder"/> class.
        /// </summary>
        /// <param name="releasabilityEditorModelBuilder">Model builder to build a <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Model builder to build a <see cref="ClassificationEditorModel"/>.</param>
        /// <param name="currentUser">The current user.</param>
        public NewRecordActionViewModelBuilder(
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
        /// Method for building a <see cref="NewRecordActionViewModel"/>.
        /// </summary>
        /// <returns>A built view model.</returns>
        public NewRecordActionViewModel Build()
        {
            _viewModelBuilding = default(NewRecordActionViewModel);

            if (_recordAgendaItem == null)
            {
                _viewModelBuilding = new NewRecordActionViewModel();
            }
            else
            {
                _viewModelBuilding = new NewRecordActionViewModel(_recordAgendaItem);
            }

            BuildClassificationAndReleasabilityModels();

            return _viewModelBuilding;
        }

        /// <summary>
        /// Method for setting the <see cref="RecordAgendaItem"/> to build the view model with.
        /// </summary>
        /// <param name="recordAgendaItem">The <see cref="RecordAgendaItem"/> to build the view model with.</param>
        /// <returns>This builder.</returns>
        public NewRecordActionViewModelBuilder WithRecordAgendaItem(RecordAgendaItem recordAgendaItem)
        {
            _recordAgendaItem = recordAgendaItem
                ?? throw new ArgumentNullException(nameof(recordAgendaItem), "Cannot be null");

            return this;
        }

        /// <summary>
        /// Method for building the Classification and Releasability Editor Models.
        /// </summary>
        private void BuildClassificationAndReleasabilityModels()
        {
            // Use the Meeting's Releasability by default.
            var selectedReleasability = _recordAgendaItem.RecordSectionHeader.Record.Meeting.Releasability;
            _viewModelBuilding.Releasability = _releasabilityEditorModelBuilder
                .SetEditorUser(_currentUser)
                .SetSelectedReleasability(selectedReleasability)
                .Build();

            // Use the Meeting's Classification by default.
            var selectedClassification = _recordAgendaItem.RecordSectionHeader.Record.Meeting.Classification;
            _viewModelBuilding.Classification = _classificationEditorModelBuilder
                .SetSelectedClassification(selectedClassification.Id)
                .Build();
        }
    }
}
