using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.Editors.ActioneeList;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.ActionItems
{
    /// <summary>
    /// Builder to populate a <see cref="NewRecordActionItemViewModel"/>.
    /// </summary>
    public class NewRecordActionItemViewModelBuilder
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to populate.
        /// </summary>
        private NewRecordActionItemViewModel _viewModel;

        /// <summary>
        /// <see cref="ReportAgendaItem"/> the item is being raised against.
        /// </summary>
        private ReportAgendaItem _reportAgendaItem;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewRecordActionItemViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewRecordActionItemViewModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the <see cref="ReportAgendaItem"/> the <see cref="RecordActionItem"/> is being raised against.
        /// </summary>
        /// <param name="reportAgendaItem"><see cref="ReportAgendaItem"/> being raised against.</param>
        /// <returns>This builder.</returns>
        /// <remarks>
        /// Setting the agenda item is optional if using <see cref="SetViewModel"/> (it will be set using the value of
        /// <see cref="NewRecordActionItemViewModel.ReportAgendaItemId"/>.
        /// </remarks>
        public NewRecordActionItemViewModelBuilder SetReportAgendaItem(ReportAgendaItem reportAgendaItem)
        {
            _reportAgendaItem = reportAgendaItem;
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
            SetReportAgendaItem(_unitOfWork.GetRepository<ReportAgendaItem>().Get(_viewModel.ReportAgendaItemId));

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

            _viewModel.ReportAgendaItemId = _reportAgendaItem.Id;
            PopulateActionees();

            return _viewModel;
        }

        /// <summary>
        /// Populates <see cref="NewRecordActionItemViewModel.Actionees"/>.
        /// </summary>
        private void PopulateActionees()
        {
            // Get available actionees.
            var actionees = GetAvailableActionees();

            // Convert actionees to view models and re-order.
            var listItems = actionees
                .Select(actionee => new ActioneeListViewModelItem(actionee))
                .OrderBy(actionee => actionee.Value)
                .ToList();

            // Assign actionees to view model.
            _viewModel.Actionees.ExplicitlyIncludedActionees.Items = listItems;
            _viewModel.Actionees.SelfExemptedActionees.Items = listItems;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_reportAgendaItem == null)
            {
                throw new BuilderException(
                    $"{nameof(SetReportAgendaItem)} not called or set to null.",
                    nameof(SetReportAgendaItem));
            }
        }

        /// <summary>
        /// Gets the <see cref="DocumentOwner"/>s that can be actionees for the new action item.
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
            availableActionees.Add(_reportAgendaItem.Report_Section_Header.Report.Meeting.Group.SupportStaff);
            availableActionees.AddRange(
                _reportAgendaItem.Report_Section_Header.Report.Meeting.Releasability.AllNations);

            return availableActionees;
        }
    }
}