using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.App.Web.Models.Groups.AdditionalRoles
{
    /// <summary>
    /// Builder for a <see cref="AdditionalRolesViewModel"/>.
    /// </summary>
    public class AdditionalRolesViewModelBuilder
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Group that the roles are to be retrieved for.
        /// </summary>
        private Group _group;

        /// <summary>
        /// Initializes a new instance of the <see cref="AdditionalRolesViewModelBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaciton with the database</param>
        public AdditionalRolesViewModelBuilder(UnitOfWork unitOfWork)
        {
            unitOfWork.EnsureNotNull(nameof(unitOfWork));
            _unitOfWork = unitOfWork;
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

            var viewModel = new AdditionalRolesViewModel()
            {
                GroupId = _group.Id,
                ChairpersonRole = GetSingleRoleViewModel(AdditionalRole.Chairperson),
                ViceChairpersonRole = GetSingleRoleViewModel(AdditionalRole.ViceChairperson),
                CoChairpersonRole = GetSingleRoleViewModel(AdditionalRole.CoChairperson)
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
            var account = _group.Accounts.FirstOrDefault(searchedAccount => searchedAccount.AdditionalRole == role);
            var chairpersonViewModel = new AdditionalRoleUserViewModel()
            {
                UserId = account?.User.Id,
                Role = role,
                UserName = account?.User.DisplayName
            };

            return chairpersonViewModel;
        }
    }
}