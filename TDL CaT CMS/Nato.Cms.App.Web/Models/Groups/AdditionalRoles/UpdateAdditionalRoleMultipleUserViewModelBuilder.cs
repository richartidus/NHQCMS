using System.Linq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models.DistributionLists;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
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
        private const string AdditionalRolesControllerUrl = "AdditionalRoles";

        /// <summary>
        /// The unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// The group to construct the view model with.
        /// </summary>
        private Group _group;

        /// <summary>
        /// The <see cref="AdditionalRole"/> to construct the view model with.
        /// </summary>
        private AdditionalRole _additionalRole;

        /// <summary>
        /// The <see cref="IUrlService"/> to construct the view model with.
        /// </summary>
        private IUrlService _urlService;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAdditionalRoleMultipleUserViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public UpdateAdditionalRoleMultipleUserViewModelBuilder(UnitOfWork unitOfWork, IUrlService urlService)
        {
            unitOfWork.EnsureNotNull(nameof(UnitOfWork));
            urlService.EnsureNotNull(nameof(IUrlService));

            _unitOfWork = unitOfWork;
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
        /// Sets the <see cref="AdditionalRole"/> option within the builder.
        /// </summary>
        /// <param name="additionalRole">Account role to set within the builder.</param>
        /// <returns>The builder, with the <see cref="AdditionalRole"/> option set.</returns>
        public UpdateAdditionalRoleMultipleUserViewModelBuilder WithAdditionalRole(AdditionalRole additionalRole)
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

            var viewModel = new UpdateAdditionalRoleMultipleUserViewModel()
            {
                GroupId = _group.Id,
                Role = _additionalRole,
                IncludedUsers = GetIncludedUsersViewModel()
            };

            return viewModel;
        }

        /// <summary>
        /// Retrieve the currently selected <see cref="User"/> Id.
        /// </summary>
        /// <returns>The currently selected <see cref="User"/> Id.</returns>
        private int? GetSelectedUserId()
        {
            return _group.Accounts.FirstOrDefault(account => account.AdditionalRole == _additionalRole)?.Id;
        }

        /// <summary>
        /// Valdidate that the builder is in a state that is valid.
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
            var users = _group.Accounts
                .Where(account => account.AdditionalRole == _additionalRole && account.Status == AccountStatus.Activated)
                .Select(account => account.User);

            var peoplePickerViewModel = new PeoplePickerViewModel()
            {
                SelectedUsers = users.Select(user => new PeoplePickerItemViewModel(user)),
                AutoCompleteAction = _urlService.GetAbsoluteUrl(
                   AdditionalRolesControllerUrl,
                   nameof(AdditionalRolesController.SearchRoleUsers),
                   new { groupId = _group.Id, role = _additionalRole }),

                NewRowAction = _urlService.GetAbsoluteUrl(
                    AdditionalRolesControllerUrl, nameof(AdditionalRolesController.GetIncludedUserRow), new { groupId = _group.Id })
            };

            return peoplePickerViewModel;
        }
    }
}