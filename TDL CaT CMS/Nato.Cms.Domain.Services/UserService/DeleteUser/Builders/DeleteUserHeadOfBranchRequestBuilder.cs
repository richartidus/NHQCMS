using System;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserHeadOfBranchRequest"/>
    /// </summary>
    public class DeleteUserHeadOfBranchRequestBuilder : IDeleteUserHeadOfBranchRequestBuilder
    {
        /// <summary>
        /// Validator to get details from
        /// </summary>
        private readonly IDeleteUserHeadOfBranchValidator _validator;


        /// <summary>
        /// Service for interaction with <see cref="Branch"/> entitities.
        /// </summary>
        private readonly IBranchService _branchService;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserHeadOfBranchRequest"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserHeadOfBranchRequestBuilder"/> class.
        /// </summary>
        /// <param name="validator">The <see cref="DeleteUserHeadOfBranchValidator"/> to set.</param>
        /// <param name="branchService">Service to interact with <see cref="Branch"/> entities.</param>
        public DeleteUserHeadOfBranchRequestBuilder(
            DeleteUserHeadOfBranchValidator validator,
            IBranchService branchService)
        {
            _validator = validator
                ?? throw new ArgumentNullException(nameof(validator), "Cannot be null");
            _branchService = branchService
                ?? throw new ArgumentNullException(nameof(branchService), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserHeadOfBranchRequest"/> object for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserHeadOfBranchRequest"/> object for.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserHeadOfBranchRequestBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserHeadOfBranchRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserHeadOfBranchRequest"/>.</returns>
        public DeleteUserHeadOfBranchRequest Build()
        {
            Validate();
            return new DeleteUserHeadOfBranchRequest()
            {
                User = _user,
                BranchesUserIsHeadOf = _branchService.GetAll(true)
                .Where(b => b.BranchHead.Id == _user.Id)
                .AsEnumerable()
                .ToList()
            };
        }

        /// <summary>
        /// Method for ensureing the builder is in the correct state to build.
        /// </summary>
        private void Validate()
        {
            if (_user == null)
            {
                throw new BuilderException($"{nameof(SetUser)} not called", nameof(_user));
            }
        }
    }
}
