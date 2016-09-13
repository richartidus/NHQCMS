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
    /// Builder to populate a <see cref="RecordActionItemStatusViewModel"/>.
    /// </summary>
    public class RecordActionItemStatusViewModelBuilder
    {
        /// <summary>
        /// Service to use for checking permissions.
        /// </summary>
        private readonly IPermissionChecker _permissionChecker;

        /// <summary>
        /// The view model that will be populated.
        /// </summary>
        private RecordActionItemStatusViewModel _viewModel;

        /// <summary>
        /// The <see cref="RecordActionItem"/> to be represented by the view model.
        /// </summary>
        private RecordActionItem _recordActionItem;

        /// <summary>
        /// The <see cref="User"/> that is viewing the model.
        /// </summary>
        private User _currentUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="RecordActionItemStatusViewModelBuilder"/> class.
        /// </summary>
        /// <param name="permissionChecker">Service to use for checking permissions.</param>
        public RecordActionItemStatusViewModelBuilder(IPermissionChecker permissionChecker)
        {
            if (permissionChecker == null)
            {
                throw new ArgumentNullException(nameof(permissionChecker));
            }

            _permissionChecker = permissionChecker;
        }

        /// <summary>
        /// Sets the <see cref="RecordActionItem"/> to populate the view model from.
        /// </summary>
        /// <param name="recordActionItem"><see cref="RecordActionItem"/> to populate from.</param>
        /// <returns>This builder.</returns>
        public RecordActionItemStatusViewModelBuilder SetRecordActionItem(RecordActionItem recordActionItem)
        {
            _recordActionItem = recordActionItem;
            return this;
        }

        /// <summary>
        /// Sets the <see cref="User"/> that will be viewing the built view model.
        /// </summary>
        /// <param name="currentUser"><see cref="User"/> that will view the built model.</param>
        /// <returns>This builder.</returns>
        public RecordActionItemStatusViewModelBuilder SetCurrentUser(User currentUser)
        {
            _currentUser = currentUser;
            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>Populated <see cref="RecordActionItemStatusViewModel"/>.</returns>
        public RecordActionItemStatusViewModel Build()
        {
            Validate();

            // Re-initialise the view model here. This fixes the same object being re-used if the builder is re-used.
            _viewModel = new RecordActionItemStatusViewModel();

            PopulateStandardProperties();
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
            if (_recordActionItem == null)
            {
                throw new BuilderException(
                    $"{nameof(SetRecordActionItem)} not called or set to null.",
                    nameof(SetRecordActionItem));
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
            _viewModel.Id = _recordActionItem.Id;
            _viewModel.FormattedNumber = _recordActionItem.FormattedNumber;
            _viewModel.Action = _recordActionItem.Action;
            _viewModel.Deadline = _recordActionItem.Deadline;
            _viewModel.SilentProcedure = _recordActionItem.SilentProcedure;
            _viewModel.State = _recordActionItem.State;
            _viewModel.MeetingId = _recordActionItem.Meeting.Id;
        }

        /// <summary>
        /// Populates the actionee properties of the view model.
        /// </summary>
        private void PopulateActionees()
        {
            _viewModel.IncludeAll = _recordActionItem.IncludeAllActionees;

            if (_recordActionItem.IncludeAllActionees == false)
            {
                _viewModel.IncludedActionees = _recordActionItem
                    .ExplicitlyIncludedActionees
                    .Select(actionee => new ActioneeViewModel(actionee));
            }

            _viewModel.ExemptActionees = _recordActionItem
                .SelfExemptedActionees
                .Select(actionee => new ActioneeViewModel(actionee));
        }

        /// <summary>
        /// Populates the <see cref="RecordActionItemStatusViewModel.ResponsesReceived"/> property.
        /// </summary>
        private void PopulateResponsesReceived()
        {
            // If there are no responses (null) set view model to an empty list to prevent null exceptions in loops.
            if (_recordActionItem.ActionItemResponses == null)
            {
                _viewModel.ResponsesReceived = new List<ActionItemResponse>();
            }
            else
            {
                _viewModel.ResponsesReceived = _recordActionItem.ActionItemResponses;
            }
        }

        /// <summary>
        /// Populates the <see cref="RecordActionItemStatusViewModel.CanRespond"/> property.
        /// </summary>
        private void PopulateCanRespond()
        {
            var canRespond = true;

            // Ensure the item is accepting responses.
            if (_recordActionItem.AcceptingResponses == false)
            {
                canRespond = false;
            }

            // Ensure the user has the correct permission to respond to the item.
            if (_permissionChecker.HasPermission(
                _recordActionItem.Meeting.Group.GetAccount(_currentUser),
                Permission.MeetingsActionItemResponse) == false)
            {
                canRespond = false;
            }

            // Ensure the user's participating entity has not self-exempted.
            if (_recordActionItem.SelfExemptedActionees.Contains(_currentUser.GetParticipatingEntity()))
            {
                canRespond = false;
            }

            // Ensure the user's participating entity is an included actionee.
            if (_recordActionItem.IncludeAllActionees == false
                && _recordActionItem.ExplicitlyIncludedActionees.Contains(_currentUser.GetParticipatingEntity()) == false)
            {
                canRespond = false;
            }

            _viewModel.CanRespond = canRespond;
        }
    }
}