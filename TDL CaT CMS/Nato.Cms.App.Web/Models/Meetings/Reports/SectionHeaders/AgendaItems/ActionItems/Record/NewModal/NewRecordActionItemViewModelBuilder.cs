using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Editors.ActioneeList;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.NewModal
{
    /// <summary>
    /// Builder to populate a <see cref="NewRecordActionItemViewModel"/>.
    /// </summary>
    public class NewRecordActionItemViewModelBuilder : BaseActionItemViewModelBuilder
    {
        /// <summary>
        /// View model to populate.
        /// </summary>
        private NewRecordActionItemViewModel _viewModel;

        /// <summary>
        /// <see cref="RecordAgendaItem"/> the item is being raised against.
        /// </summary>
        private RecordAgendaItem _recordAgendaItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewRecordActionItemViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewRecordActionItemViewModelBuilder(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Gets the <see cref="Meeting"/> that the <see cref="RecordActionItem"/> will be associated with.
        /// </summary>
        protected override Meeting Meeting => _recordAgendaItem.RecordSectionHeader.Record.Meeting;

        /// <summary>
        /// Sets the <see cref="RecordAgendaItem"/> the <see cref="RecordActionItem"/> is being raised against.
        /// </summary>
        /// <param name="recordAgendaItem"><see cref="RecordAgendaItem"/> being raised against.</param>
        /// <returns>This builder.</returns>
        /// <remarks>
        /// Setting the agenda item is optional if using <see cref="SetViewModel"/> (it will be set using the value of
        /// <see cref="NewRecordActionItemViewModel.RecordAgendaItemId"/>).
        /// </remarks>
        public NewRecordActionItemViewModelBuilder SetRecordAgendaItem(RecordAgendaItem recordAgendaItem)
        {
            _recordAgendaItem = recordAgendaItem;
            return this;
        }

        /// <summary>
        /// Sets the view model to populate.
        /// </summary>
        /// <param name="viewModel"><see cref="NewRecordActionItemViewModel"/> to populate.</param>
        /// <returns>This builder.</returns>
        /// <remarks>Setting the view model is optional. If one is not provided, a new model will be created.</remarks>
        public NewRecordActionItemViewModelBuilder SetViewModel(NewRecordActionItemViewModel viewModel)
        {
            _viewModel = viewModel;
            SetRecordAgendaItem(UnitOfWork.GetRepository<RecordAgendaItem>().Get(_viewModel.RecordAgendaItemId));

            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Populated <see cref="NewRecordActionItemViewModel"/>.</returns>
        public NewRecordActionItemViewModel Build()
        {
            Validate();

            if (_viewModel == null)
            {
                // View model was not provided, make a new one.
                _viewModel = new NewRecordActionItemViewModel();
            }

            _viewModel.RecordAgendaItemId = _recordAgendaItem.Id;
            _viewModel.AvailableRecordActions = new SelectList(
                _recordAgendaItem.RecordActions.OrderBy(recordAction => recordAction.Position),
                "Id",
                "Description");

            var nextNumber = _recordAgendaItem.RecordSectionHeader.Record.GetNextRecordActionItemNumber(Meeting);
            _viewModel.NextActionItemNumber = $"{Meeting.Number:D2}/{nextNumber:D2}";

            PopulateActionees();

            return _viewModel;
        }

        /// <summary>
        /// Populates <see cref="BaseActionItemViewModel.Actionees"/>.
        /// </summary>
        private void PopulateActionees()
        {
            // Get available actionees.
            var actionees = GetAvailableActionees();

            // Convert actionees to view models and re-order.
            var listItems = actionees
                .Select(actionee => new ActioneeListViewModelItem(actionee))
                .OrderBy(actionee => actionee.Label)
                .ToList();

            // Assign actionees to view model.
            _viewModel.Actionees.ExplicitlyIncludedActionees.Items = listItems;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_recordAgendaItem == null)
            {
                throw new BuilderException(
                    $"{nameof(SetRecordAgendaItem)} not called or set to null.",
                    nameof(SetRecordAgendaItem));
            }
        }
    }
}