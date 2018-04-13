using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Models.Groups.AdditionalRoles
{
    /// <summary>
    /// Builder for a <see cref="AdditionalRolesViewModel"/>.
    /// </summary>
    public class AdditionalRolesViewModelBuilder
    {
        /// <summary>
        /// Gets or sets the service for interaction with <see cref="AdditionalAccountRole"/> entities.
        /// </summary>
        private readonly IAdditionalAccountRoleService _accountRoleService;

        /// <summary>
        /// Group that the roles are to be retrieved for.
        /// </summary>
        private Group _group;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdditionalRolesViewModelBuilder"/> class.
        /// </summary>
        /// <param name="accountRoleService">The account role service for interaction with <see cref="AdditionalAccountRole"/> entities.</param>
        public AdditionalRolesViewModelBuilder(IAdditionalAccountRoleService accountRoleService)
        {
            _accountRoleService = accountRoleService ?? throw new ArgumentNullException(nameof(accountRoleService), "Additional Account Role service cannot be null.");
        }

        /// <summary>
        /// Sets the <see cref="Group"/> option within the builder.
        /// </summary>
        /// <param name="group">Group to set as a parameter within the builder.</param>
        /// <returns>Builder with the <see cref="Group"/> option set.</returns>
        public AdditionalRolesViewModelBuilder WithGroup(Group group)
        {
            _group = group;
            return this;
        }

        /// <summary>
        /// Build the view model.
        /// </summary>
        /// <returns>Constructed view model.</returns>
        public AdditionalRolesViewModel Build()
        {
            Validate();

            var viewModel = new AdditionalRolesViewModel
            {
                GroupId = _group.Id,
                ChairpersonRole = GetSingleRoleViewModel(AdditionalRole.Chairperson),
                ChairpersonRoleAbbreviation = GetAbbreviationForAdditionalRole(AdditionalRole.Chairperson),
                CoChairpersonRoleUsers = GetMultipleRoleViewModel(AdditionalRole.CoChairperson),
                CoChairpersonRoleAbbreviation = GetAbbreviationForAdditionalRole(AdditionalRole.CoChairperson),
                ViceChairpersonRole = GetSingleRoleViewModel(AdditionalRole.ViceChairperson),
                ViceChairpersonRoleAbbreviation = GetAbbreviationForAdditionalRole(AdditionalRole.ViceChairperson),
                CoViceChairpersonRoleUsers = GetMultipleRoleViewModel(AdditionalRole.CoViceChairperson),
                CoViceChairpersonRoleAbbreviation = GetAbbreviationForAdditionalRole(AdditionalRole.CoViceChairperson),
                SecretaryRoleUsers = GetMultipleRoleViewModel(AdditionalRole.Secretary),
                SecretaryRoleAbbreviation = GetAbbreviationForAdditionalRole(AdditionalRole.Secretary)
            };

            return viewModel;
        }

        /// <summary>
        /// Validate that the builder is in a state to build.
        /// </summary>
        /// <exception cref="BuilderException">Exception thrown if builder is in an invalid state.</exception>
        private void Validate()
        {
            if (_group == null)
            {
                throw new BuilderException("Group cannot be null.", nameof(_group));
            }
        }

        /// <summary>
        /// Construct a view model representing a single <see cref="AdditionalRole"/>.
        /// </summary>
        /// <param name="role">Role to construct view model with.</param>
        /// <returns>Constructed view model.</returns>
        private AdditionalRoleUserViewModel GetSingleRoleViewModel(AdditionalRole role)
        {
            var account = _group.Accounts.FirstOrDefault(searchedAccount => searchedAccount.AdditionalAccountRole?.Role == role);
            var viewModel = new AdditionalRoleUserViewModel
            {
                UserId = account?.User.Id,
                UserName = account?.User.DisplayName,
            };

            return viewModel;
        }

        /// <summary>
        /// Constructs a view model containing multiple <see cref="AdditionalRole"/>s.
        /// </summary>
        /// <param name="role">Role to construct view model with.</param>
        /// <returns>Constructed view model.</returns>
        private IEnumerable<AdditionalRoleUserViewModel> GetMultipleRoleViewModel(AdditionalRole role)
        {
            var accounts = _group.Accounts.Where(searchAccount => searchAccount.AdditionalAccountRole?.Role == role);
            var viewModels = accounts.Select(account => new AdditionalRoleUserViewModel
            {
                UserId = account.User.Id,
                UserName = account.User.DisplayName
            });

            return viewModels;
        }

        /// <summary>
        /// Retrieve the abbreviation for the <see cref="AdditionalAccountRole"/>.
        /// </summary>
        /// <param name="role">The additional role to retrieve the abbreviation from.</param>
        /// <returns>The abbreviation for the provided <see cref="AdditionalAccountRole"/>.</returns>
        private string GetAbbreviationForAdditionalRole(AdditionalRole role)
        {
            var additionalrole = _accountRoleService.GetRole(role);
            return additionalrole.Abbreviation;
        }
    }
}