using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.Editors.ActioneeList;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Record.UpdateModal
{
    /// <summary>
    /// Builder to populate a <see cref="UpdateRecordActionItemViewModel"/>.
    /// </summary>
    public class UpdateRecordActionItemViewModelBuilder
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to populate.
        /// </summary>
        private UpdateRecordActionItemViewModel _viewModel;

        /// <summary>
        /// <see cref="RecordActionItem"/> to be represented.
        /// </summary>
        private RecordActionItem _recordActionItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateRecordActionItemViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public UpdateRecordActionItemViewModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the <see cref="RecordActionItem"/> that the view model represents.
        /// </summary>
        /// <param name="recordActionItem"><see cref="RecordActionItem"/> being edited.</param>
        /// <returns>This builder.</returns>
        /// <remarks>
        /// Setting the item is optional if using <see cref="SetViewModel"/> (it will be set using the value of
        /// <see cref="UpdateRecordActionItemViewModel.Id"/>).
        /// </remarks>
        public UpdateRecordActionItemViewModelBuilder SetRecordActionItem(RecordActionItem recordActionItem)
        {
            _recordActionItem = recordActionItem;
            return this;
        }

        /// <summary>
        /// Sets the view model to populate.
        /// </summary>
        /// <param name="viewModel"><see cref="UpdateRecordActionItemViewModel"/> to populate.</param>
        /// <returns>This builder.</returns>
        /// <remarks>Setting the view model is optional. If one is not provided, a new model will be created.</remarks>
        public UpdateRecordActionItemViewModelBuilder SetViewModel(UpdateRecordActionItemViewModel viewModel)
        {
            _viewModel = viewModel;
            SetRecordActionItem(_unitOfWork.GetRepository<RecordActionItem>().Get(_viewModel.Id));

            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Populated <see cref="UpdateRecordActionItemViewModel"/>.</returns>
        public UpdateRecordActionItemViewModel Build()
        {
            Validate();

            if (_viewModel == null)
            {
                // View model was not provided, make a new one.
                _viewModel = new UpdateRecordActionItemViewModel();
                PopulateProperties();
            }

            PopulateActionees();

            return _viewModel;
        }

        private void PopulateProperties()
        {
            _viewModel.Id = _recordActionItem.Id;
            _viewModel.Action = _recordActionItem.Action;
            _viewModel.Deadline = _recordActionItem.Deadline;
            _viewModel.SilentProcedure = _recordActionItem.SilentProcedure;
            _viewModel.State = _recordActionItem.State;
        }

        /// <summary>
        /// Populates <see cref="BaseRecordActionItemViewModel.Actionees"/>.
        /// </summary>
        private void PopulateActionees()
        {
            // Get available actionees.
            var actionees = GetAvailableActionees();

            // Convert actionees to view models and re-order.
            var listItems = actionees
                .Where(actionee => _recordActionItem.SelfExemptedActionees.Contains(actionee) == false)
                .Select(actionee => new ActioneeListViewModelItem(actionee))
                .OrderBy(actionee => actionee.Label)
                .ToList();

            // Assign actionees to view model.
            _viewModel.Actionees.ExplicitlyIncludedActionees.Items = listItems;

            if (_recordActionItem.SelfExemptedActionees.Any())
            {
                _viewModel.Actionees.SelfExemptedActionees = string.Join(
                    ", ",
                    _recordActionItem.SelfExemptedActionees.Select(actionee => actionee.Abbreviation));
            }

            _viewModel.Actionees.IncludeAllActionees = _recordActionItem.IncludeAllActionees;

            if (_recordActionItem.IncludeAllActionees == false)
            {
                foreach (var actioneeOption in _viewModel.Actionees.ExplicitlyIncludedActionees.Items)
                {
                    if (
                        _recordActionItem.ExplicitlyIncludedActionees.Select(actionee => actionee.Id)
                            .Contains(actioneeOption.Value))
                    {
                        actioneeOption.Checked = true;
                    }
                }
            }
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_recordActionItem == null)
            {
                throw new BuilderException(
                    $"{nameof(SetRecordActionItem)} not called or set to null.",
                    nameof(SetRecordActionItem));
            }
        }

        /// <summary>
        /// Gets the <see cref="DocumentOwner"/>s that can be actionees for a <see cref="RecordActionItem"/>.
        /// </summary>
        /// <returns>List of actionees.</returns>
        /// <remarks>
        /// Available actionees consist of:
        /// 1) All <see cref="NatoBody"/> entities.
        /// 2) The <see cref="SupportStaff"/> entity assigned to the <see cref="Group"/> the action item is being
        ///    raised against.
        /// 3) All <see cref="Nation"/> entities in the <see cref="Releasability"/> of the <see cref="Meeting"/>.
        /// </remarks>
        private IEnumerable<DocumentOwner> GetAvailableActionees()
        {
            var availableActionees = new List<DocumentOwner>();

            availableActionees.AddRange(_unitOfWork.GetRepository<NatoBody>().Get());
            availableActionees.Add(_recordActionItem.Meeting.Group.SupportStaff);
            availableActionees.AddRange(_recordActionItem.Meeting.Releasability.AllNations);

            return availableActionees;
        }
    }
}