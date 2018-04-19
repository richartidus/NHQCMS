using System.Linq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models.DistributionLists;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Services.UrlService;

namespace Nato.Cms.App.Web.Models.Groups.AdditionalRoles
{
    /// <summary>
    /// Builder for the construction of a <see cref="UpdateAdditionalRoleMultipleUserViewModel"/>.
    /// </summary>
    public class UpdateAdditionalRoleMultipleUserViewModelBuilder
    {
        /// <summary>
        /// The controller url.
        /// </summary>
        private const string AdditionalRolesControllerUrl = "AdditionalAccountRole";

        /// <summary>
        /// The group to construct the view model with.
        /// </summary>
        private Group _group;

        /// <summary>
        /// The <see cref="AdditionalAccountRole"/> to construct the view model with.
        /// </summary>
        private AdditionalAccountRole _additionalRole;

        /// <summary>
        /// The <see cref="IUrlService"/> to construct the view model with.
        /// </summary>
        private readonly IUrlService _urlService;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAdditionalRoleMultipleUserViewModelBuilder"/> class.
        /// </summary>
        /// <param name="urlService">Unit of work for interaction with the database.</param>
        public UpdateAdditionalRoleMultipleUserViewModelBuilder(IUrlService urlService)
        {
            urlService.EnsureNotNull(nameof(IUrlService));
            _urlService = urlService;
        }

        /// <summary>
        /// Sets the <see cref="Group"/> option within the builder.
        /// </summary>
        /// <param name="group">Group to set within the builder.</param>
        /// <returns>The builder, with the <see cref="Group"/> option set.</returns>
        public UpdateAdditionalRoleMultipleUserViewModelBuilder WithGroup(Group group)
        {
            _group = group;
            return this;
        }

        /// <summary>
        /// Sets the <see cref="AdditionalAccountRole"/> option within the builder.
        /// </summary>
        /// <param name="additionalRole">Account role to set within the builder.</param>
        /// <returns>The builder, with the <see cref="AdditionalAccountRole"/> option set.</returns>
        public UpdateAdditionalRoleMultipleUserViewModelBuilder WithAdditionalRole(AdditionalAccountRole additionalRole)
        {
            _additionalRole = additionalRole;
            return this;
        }

        /// <summary>
        /// Construct the <see cref="UpdateAdditionalRoleMultipleUserViewModel"/>.
        /// </summary>
        /// <returns>The constructed <see cref="UpdateAdditionalRoleMultipleUserViewModel"/>.</returns>
        public UpdateAdditionalRoleMultipleUserViewModel Build()
        {
            Validate();

            var viewModel = new UpdateAdditionalRoleMultipleUserViewModel
            {
                GroupId = _group.Id,
                Role = _additionalRole.Role,
                IncludedUsers = GetIncludedUsersViewModel()
            };

            return viewModel;
        }

        /// <summary>
        /// Validate that the builder is in a state that is valid.
        /// </summary>
        /// <exception cref="BuilderException">Thrown when the builder is invalid.</exception>
        private void Validate()
        {
            if (_group == null)
            {
                throw new BuilderException($"{nameof(WithGroup)} not called. Group is null.", nameof(WithGroup));
            }
        }

        /// <summary>
        /// Construct a <see cref="PeoplePickerViewModel"/>.
        /// </summary>
        /// <returns>Constructed view model.</returns>
        private PeoplePickerViewModel GetIncludedUsersViewModel()
        {
            var users = _additionalRole.Accounts
                .Where(account => _group.Id == account.Group.Id && account.Status == AccountStatus.Activated)
                .Select(account => account.User);

            var peoplePickerViewModel = new PeoplePickerViewModel
            {
                SelectedUsers = users.Select(user => new PeoplePickerItemViewModel(user)),
                AutoCompleteAction = _urlService.GetAbsoluteUrl(
                   AdditionalRolesControllerUrl,
                   nameof(AdditionalAccountRoleController.SearchRoleUsers),
                   new { groupId = _group.Id, role = _additionalRole.Role }),

                NewRowAction = _urlService.GetAbsoluteUrl(
                    AdditionalRolesControllerUrl, nameof(AdditionalAccountRoleController.GetIncludedUserRow), new { groupId = _group.Id })
            };

            return peoplePickerViewModel;
        }
    }
}