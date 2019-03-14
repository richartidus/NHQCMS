using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Validator to ensure that the user being deleted is not a Head of Branch.
    /// </summary>
    public class DeleteUserHeadOfBranchValidator : BaseDeleteUserValidator, IDeleteUserHeadOfBranchValidator, IDeleteUserValidator
    {
        /// <summary>
        /// Service for interactions with <see cref="Branch"/>.
        /// </summary>
        private readonly IBranchService _branchService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserHeadOfBranchValidator"/> class.
        /// </summary>
        /// <param name="branchService">Branch service.</param>
        public DeleteUserHeadOfBranchValidator(IBranchService branchService)
        {
            _branchService = branchService
                ?? throw new ArgumentNullException(nameof(branchService), "cannot be null");
        }

        /// <summary>
        /// Method for checking if the current <see cref="User"/> is <see cref="Branch.BranchHead"/>.
        /// </summary>
        /// <param name="user">Instance of current <see cref="User"/>.</param>
        /// <returns>Returns true if <see cref="User"/> is not the <see cref="Branch.BranchHead"/>.</returns>
        public override bool CanBeDeleted(User user)
        {
            return _branchService.GetAll().
                Any(b => b.BranchHead.Id == user.Id) == false;
        }
    }
}
