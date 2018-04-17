using System.Linq;
using System.Web.Mvc;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.GroupServices.AdditionalRolesService;

namespace Nato.Cms.App.Web.Models.Groups.AdditionalRoles
{
    /// <summary>
    /// Builder for the construction of a <see cref="UpdateAdditionalRoleSingleUserViewModel"/>.
    /// </summary>
    public class UpdateAdditionalRoleSingleUserViewModelBuilder
    {
        /// <summary>
        /// The group to construct the view model with.
        /// </summary>
        private Group _group;

        /// <summary>
        /// The <see cref="AdditionalAccountRole"/> to construct the view model with.
        /// </summary>
        private AdditionalAccountRole _additionalRole;

        /// <summary>
        /// Sets the <see cref="Group"/> option within the builder.
        /// </summary>
        /// <param name="group">Group to set within the builder.</param>
        /// <returns>The builder, with the <see cref="Group"/> option set.</returns>
        public UpdateAdditionalRoleSingleUserViewModelBuilder WithGroup(Group group)
        {
            _group = group;
            return this;
        }

        /// <summary>
        /// Sets the <see cref="AdditionalAccountRole"/> option within the builder.
        /// </summary>
        /// <param name="additionalRole">Account role to set within the builder.</param>
        /// <returns>The builder, with the <see cref="AdditionalAccountRole"/> option set.</returns>
        public UpdateAdditionalRoleSingleUserViewModelBuilder WithAdditionalRole(AdditionalAccountRole additionalRole)
        {
            _additionalRole = additionalRole;
            return this;
        }

        /// <summary>
        /// Construct the <see cref="UpdateAdditionalRoleSingleUserViewModel"/>.
        /// </summary>
        /// <returns>The constructed <see cref="UpdateAdditionalRoleSingleUserViewModel"/>.</returns>
        public UpdateAdditionalRoleSingleUserViewModel Build()
        {
            Validate();

            var viewModel = new UpdateAdditionalRoleSingleUserViewModel
            {
                GroupId = _group.Id,
                Role = _additionalRole.Role,
                SelectedUserId = GetSelectedUserId(),
                AvailableUsers = GetAvailableUsers(),
            };

            return viewModel;
        }

        /// <summary>
        /// Retrieve the currently selected <see cref="User"/> Id.
        /// </summary>
        /// <returns>The currently selected <see cref="User"/> Id.</returns>
        private int? GetSelectedUserId()
        {
             return _additionalRole.Accounts.FirstOrDefault(account => account.Group.Id == _group.Id && account.Status == AccountStatus.Activated)?.Id;
        }

        /// <summary>
        /// Retrieve the select list for the available <see cref="User"/> entities for the <see cref="AccountAdditionalRole"/>.
        /// </summary>
        /// <returns>Select list containing all of the available <see cref="User"/> entities.</returns>
        private SelectList GetAvailableUsers()
        {
            var users = _group.Accounts
                .Where(account => account.Status == AccountStatus.Activated && _additionalRole.Accounts.Contains(account) == false)
                .Select(account => new { account.User.Id, Name = account.User.DisplayName });

            return new SelectList(users, "Id", "Name");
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
    }
}