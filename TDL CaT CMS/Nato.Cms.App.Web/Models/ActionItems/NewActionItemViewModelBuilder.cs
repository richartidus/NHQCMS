using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.Editors.ActioneeList;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.ActionItems
{
    /// <summary>
    /// Builder to populate a <see cref="NewActionItemViewModel"/>.
    /// </summary>
    public class NewActionItemViewModelBuilder
    {
        /// <summary>
        /// Unit of work to use for data access.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// View model to populate.
        /// </summary>
        private NewActionItemViewModel _viewModel;

        /// <summary>
        /// <see cref="Meeting"/> the action item is being raised against.
        /// </summary>
        private Meeting _meeting;

        /// <summary>
        /// Initializes a new instance of the <see cref="NewActionItemViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work to use for data access.</param>
        public NewActionItemViewModelBuilder(UnitOfWork unitOfWork)
        {
            if (unitOfWork == null)
            {
                throw new ArgumentNullException(nameof(unitOfWork));
            }

            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Sets the <see cref="Meeting"/> the <see cref="ActionItem"/> is being raised against.
        /// </summary>
        /// <param name="meeting"><see cref="Meeting"/> being raised against.</param>
        /// <returns>This builder.</returns>
        /// <remarks>
        /// Setting the meeting is optional if using <see cref="SetViewModel"/> (the meeting will be set using the
        /// value of <see cref="NewActionItemViewModel.MeetingId"/>.
        /// </remarks>
        public NewActionItemViewModelBuilder SetMeeting(Meeting meeting)
        {
            _meeting = meeting;
            return this;
        }

        /// <summary>
        /// Sets the view model to populate.
        /// </summary>
        /// <param name="viewModel"><see cref="NewActionItemViewModel"/> to populate.</param>
        /// <returns>This builder.</returns>
        /// <remarks>Setting the view model is optional. If one is not provided, a new model will be created.</remarks>
        public NewActionItemViewModelBuilder SetViewModel(NewActionItemViewModel viewModel)
        {
            _viewModel = viewModel;
            SetMeeting(_unitOfWork.GetRepository<Meeting>().Get(_viewModel.MeetingId));

            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Populated <see cref="NewActionItemViewModel"/>.</returns>
        public NewActionItemViewModel Build()
        {
            Validate();

            if (_viewModel == null)
            {
                // View model was not provided, make a new one.
                _viewModel = new NewActionItemViewModel();
            }

            _viewModel.MeetingId = _meeting.Id;
            PopulateActionees();

            return _viewModel;
        }

        /// <summary>
        /// Populates <see cref="NewActionItemViewModel.Actionees"/>.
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
            _viewModel.Actionees.IncludedActionees.Items = listItems;
            _viewModel.Actionees.ExemptActionees.Items = listItems;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_meeting == null)
            {
                throw new BuilderException($"{nameof(SetMeeting)} not called or set to null.", nameof(SetMeeting));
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
            availableActionees.Add(_meeting.Group.SupportStaff);
            availableActionees.AddRange(_meeting.Releasability.AllNations);

            return availableActionees;
        }
    }
}