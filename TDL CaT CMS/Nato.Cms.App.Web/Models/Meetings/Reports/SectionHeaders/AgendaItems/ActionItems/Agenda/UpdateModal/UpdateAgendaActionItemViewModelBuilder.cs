using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.Editors.ActioneeList;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems.Agenda.UpdateModal
{
    /// <summary>
    /// Builder to populate a <see cref="UpdateAgendaActionItemViewModel"/>.
    /// </summary>
    public class UpdateAgendaActionItemViewModelBuilder
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to populate.
        /// </summary>
        private UpdateAgendaActionItemViewModel _viewModel;

        /// <summary>
        /// <see cref="AgendaActionItem"/> to be represented.
        /// </summary>
        private AgendaActionItem _agendaActionItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAgendaActionItemViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public UpdateAgendaActionItemViewModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the <see cref="AgendaActionItem"/> that the view model represents.
        /// </summary>
        /// <param name="agendaActionItem"><see cref="AgendaActionItem"/> being edited.</param>
        /// <returns>This builder.</returns>
        /// <remarks>
        /// Setting the item is optional if using <see cref="SetViewModel"/> (it will be set using the value of
        /// <see cref="UpdateAgendaActionItemViewModel.Id"/>).
        /// </remarks>
        public UpdateAgendaActionItemViewModelBuilder SetAgendaActionItem(AgendaActionItem agendaActionItem)
        {
            _agendaActionItem = agendaActionItem;
            return this;
        }

        /// <summary>
        /// Sets the view model to populate.
        /// </summary>
        /// <param name="viewModel"><see cref="UpdateAgendaActionItemViewModel"/> to populate.</param>
        /// <returns>This builder.</returns>
        /// <remarks>Setting the view model is optional. If one is not provided, a new model will be created.</remarks>
        public UpdateAgendaActionItemViewModelBuilder SetViewModel(UpdateAgendaActionItemViewModel viewModel)
        {
            _viewModel = viewModel;
            SetAgendaActionItem(_unitOfWork.GetRepository<AgendaActionItem>().Get(_viewModel.Id));

            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Populated <see cref="UpdateAgendaActionItemViewModel"/>.</returns>
        public UpdateAgendaActionItemViewModel Build()
        {
            Validate();

            if (_viewModel == null)
            {
                // View model was not provided, make a new one.
                _viewModel = new UpdateAgendaActionItemViewModel();
                PopulateProperties();
            }

            PopulateActionees();

            return _viewModel;
        }

        private void PopulateProperties()
        {
            _viewModel.Id = _agendaActionItem.Id;
            _viewModel.Action = _agendaActionItem.Action;
            _viewModel.Deadline = _agendaActionItem.Deadline;
            _viewModel.SilentProcedure = _agendaActionItem.SilentProcedure;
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
                .Where(actionee => _agendaActionItem.SelfExemptedActionees.Contains(actionee) == false)
                .Select(actionee => new ActioneeListViewModelItem(actionee))
                .OrderBy(actionee => actionee.Label)
                .ToList();

            // Assign actionees to view model.
            _viewModel.Actionees.ExplicitlyIncludedActionees.Items = listItems;

            if (_agendaActionItem.SelfExemptedActionees.Any())
            {
                _viewModel.Actionees.SelfExemptedActionees = string.Join(
                    ", ",
                    _agendaActionItem.SelfExemptedActionees.Select(actionee => actionee.Abbreviation));
            }

            _viewModel.Actionees.IncludeAllActionees = _agendaActionItem.IncludeAllActionees;

            if (_agendaActionItem.IncludeAllActionees == false)
            {
                foreach (var actioneeOption in _viewModel.Actionees.ExplicitlyIncludedActionees.Items)
                {
                    if (
                        _agendaActionItem.ExplicitlyIncludedActionees.Select(actionee => actionee.Id)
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
            if (_agendaActionItem == null)
            {
                throw new BuilderException(
                    $"{nameof(SetAgendaActionItem)} not called or set to null.",
                    nameof(SetAgendaActionItem));
            }
        }

        /// <summary>
        /// Gets the <see cref="DocumentOwner"/>s that can be actionees for a <see cref="AgendaActionItem"/>.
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
            availableActionees.Add(_agendaActionItem.Meeting.Group.SupportStaff);
            availableActionees.AddRange(_agendaActionItem.Meeting.Releasability.AllNations);

            return availableActionees;
        }
    }
}