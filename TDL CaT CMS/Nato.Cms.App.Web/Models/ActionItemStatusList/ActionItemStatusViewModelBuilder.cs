using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.Meetings.Reports.SectionHeaders.AgendaItems.ActionItems;
using Nato.Cms.Domain.Services.PermissionService;

namespace Nato.Cms.App.Web.Models.ActionItemStatusList
{
    /// <summary>
    /// Builder to populate a <see cref="ActionItemStatusViewModel"/>.
    /// </summary>
    public class ActionItemStatusViewModelBuilder
    {
        /// <summary>
        /// Service to use for checking permissions.
        /// </summary>
        private readonly IPermissionChecker _permissionChecker;

        /// <summary>
        /// The view model that will be populated.
        /// </summary>
        private ActionItemStatusViewModel _viewModel;

        /// <summary>
        /// The <see cref="BaseActionItem"/> to be represented by the view model.
        /// </summary>
        private BaseActionItem _actionItem;

        /// <summary>
        /// The <see cref="User"/> that is viewing the model.
        /// </summary>
        private User _currentUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="ActionItemStatusViewModelBuilder"/> class.
        /// </summary>
        /// <param name="permissionChecker">Service to use for checking permissions.</param>
        public ActionItemStatusViewModelBuilder(IPermissionChecker permissionChecker)
        {
            if (permissionChecker == null)
            {
                throw new ArgumentNullException(nameof(permissionChecker));
            }

            _permissionChecker = permissionChecker;
        }

        /// <summary>
        /// Sets the <see cref="BaseActionItem"/> to populate the view model from.
        /// </summary>
        /// <param name="actionItem"><see cref="BaseActionItem"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public ActionItemStatusViewModelBuilder SetActionItem(BaseActionItem actionItem)
        {
            _actionItem = actionItem;
            return this;
        }

        /// <summary>
        /// Sets the <see cref="User"/> that will be viewing the built view model.
        /// </summary>
        /// <param name="currentUser"><see cref="User"/> that will view the built model.</param>
        /// <returns>This builder.</returns>
        public ActionItemStatusViewModelBuilder SetCurrentUser(User currentUser)
        {
            _currentUser = currentUser;
            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Populated <see cref="ActionItemStatusViewModel"/>.</returns>
        public ActionItemStatusViewModel Build()
        {
            Validate();

            // Re-initialise the view model here. This fixes the same object being re-used if the builder is re-used.
            _viewModel = new ActionItemStatusViewModel();

            PopulateStandardProperties();
            PopulateState();
            PopulateActionees();
            PopulateResponsesReceived();
            PopulateCanRespond();

            return _viewModel;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_actionItem == null)
            {
                throw new BuilderException(
                    $"{nameof(SetActionItem)} not called or set to null.",
                    nameof(SetActionItem));
            }

            if (_currentUser == null)
            {
                throw new BuilderException(
                    $"{nameof(SetCurrentUser)} not called or set to null.",
                    nameof(SetCurrentUser));
            }
        }

        /// <summary>
        /// Sets the view model properties which are directly copied from the domain object.
        /// </summary>
        private void PopulateStandardProperties()
        {
            _viewModel.Id = _actionItem.Id;
            _viewModel.FormattedNumber = _actionItem.FormattedNumber;
            _viewModel.Action = _actionItem.Action;
            _viewModel.Deadline = _actionItem.Deadline;
            _viewModel.SilentProcedure = _actionItem.SilentProcedure;
            _viewModel.MeetingId = _actionItem.Meeting.Id;
        }

        /// <summary>
        /// Populates the <see cref="ActionItemStatusViewModel.State"/> property.
        /// </summary>
        private void PopulateState()
        {
            var recordActionItem = _actionItem as RecordActionItem;

            if (recordActionItem == null)
            {
                // Not a record action item, so state is based on accepting responses.
                _viewModel.State = _actionItem.AcceptingResponses
                    ? ActionItemState.Open
                    : ActionItemState.Closed;
            }
            else
            {
                // A record action item, so use the state itself.
                _viewModel.State = recordActionItem.State;
            }
        }

        /// <summary>
        /// Populates the actionee properties of the view model.
        /// </summary>
        private void PopulateActionees()
        {
            _viewModel.IncludeAll = _actionItem.IncludeAllActionees;

            if (_actionItem.IncludeAllActionees == false)
            {
                _viewModel.IncludedActionees = _actionItem
                    .ExplicitlyIncludedActionees
                    .Select(actionee => new ActioneeViewModel(actionee));
            }

            _viewModel.ExemptActionees = _actionItem
                .SelfExemptedActionees
                .Select(actionee => new ActioneeViewModel(actionee));
        }

        /// <summary>
        /// Populates the <see cref="ActionItemStatusViewModel.MeetingsWithResponses"/> property.
        /// </summary>
        private void PopulateResponsesReceived()
        {
            // If there are no responses (null) set view model to an empty list to prevent null exceptions in loops.
            if (_actionItem.ActionItemResponses == null)
            {
                _viewModel.MeetingsWithResponses = new List<ActionItemMeetingResponsesViewModel>();
            }
            else
            {
                _viewModel.MeetingsWithResponses = GetActionItemPreviousResponses(_actionItem);
            }
        }

        /// <summary>
        /// Retrieve all of the <see cref="ActionItemResponse"/> items, included those raised at previous meetings,
        /// for an <see cref="BaseActionItem"/>.
        /// </summary>
        /// <param name="actionItem">Action Item to retrieve previous <see cref="ActionItemResponse"/> entities for.</param>
        /// <returns>Action Item Responses for the provided <see cref="BaseActionItem"/>.</returns>
        private IEnumerable<ActionItemMeetingResponsesViewModel> GetActionItemPreviousResponses(BaseActionItem actionItem)
        {
            var actionItemResponsesSummary = new List<ActionItemMeetingResponsesViewModel>();
            if (actionItem.CarriedOverFrom != null)
            {
                // If the action item was carried over, go get the previous responses.
                actionItemResponsesSummary.AddRange(GetActionItemPreviousResponses(actionItem.CarriedOverFrom));
            }

            var actionItemResponses = new ActionItemMeetingResponsesViewModel(actionItem.Meeting, actionItem.ActionItemResponses);

            actionItemResponsesSummary.Add(actionItemResponses);

            return actionItemResponsesSummary;
        }

        /// <summary>
        /// Populates the <see cref="ActionItemStatusViewModel.CanRespond"/> property.
        /// </summary>
        private void PopulateCanRespond()
        {
            var canRespond = true;

            // Ensure the item is accepting responses.
            if (_actionItem.AcceptingResponses == false)
            {
                canRespond = false;
            }

            // Ensure the user has the correct permission to respond to the item.
            if (_permissionChecker.HasPermission(
                _actionItem.Meeting.Group.GetAccount(_currentUser),
                Permission.MeetingsActionItemResponse) == false)
            {
                canRespond = false;
            }

            // Ensure the user's participating entity has not self-exempted.
            if (_actionItem.SelfExemptedActionees.Contains(_currentUser.GetParticipatingEntity()))
            {
                canRespond = false;
            }

            // Ensure the user's participating entity is an included actionee.
            if (_actionItem.IncludeAllActionees == false
                && _actionItem.ExplicitlyIncludedActionees.Contains(_currentUser.GetParticipatingEntity()) == false)
            {
                canRespond = false;
            }

            _viewModel.CanRespond = canRespond;
        }
    }
}