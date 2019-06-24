using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Validator for <see cref="Nhqc3sGlobalRole"/>s.
    /// </summary>
    public class DeleteUserGlobalRoleValidator : BaseDeleteUserValidator, IDeleteUserGlobalRoleValidator
    {
        /// <summary>
        /// Service for interaction with <see cref="Nhqc3sGlobalRole"/> entities.
        /// </summary>
        private readonly INhqc3sGlobalRoleService _nhqc3sGlobalRoleService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserGlobalRoleValidator"/> class.
        /// </summary>
        /// <param name="nhqc3sGlobalRoleService">Service for interaction with <see cref="Nhqc3sGlobalRole"/> entities.</param>
        public DeleteUserGlobalRoleValidator(INhqc3sGlobalRoleService nhqc3sGlobalRoleService)
        {
            _nhqc3sGlobalRoleService = nhqc3sGlobalRoleService
                ?? throw new ArgumentNullException(nameof(nhqc3sGlobalRoleService), "Cannot be null");
        }

        /// <summary>
        /// Method for checking to see if the given <see cref="User"/> is a <see cref="GlobalRole"/> holder.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> is a <see cref="GlobalRole"/> holder.</returns>
        public override bool CanBeDeleted(User user)
        {
            return _nhqc3sGlobalRoleService
                .GetAll()
                .Any(role => role.UserId == user.Id &&
                role.Role != GlobalRole.iHubPublishing) == false &&
                IsLastMemberOfIHubPublishing(user) == false;
        }

        /// <summary>
        /// Method for checking to see if the given <see cref="User"/> is a <see cref="GlobalRole.Director"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> is a <see cref="GlobalRole.Director"/>.</returns>
        public bool IsDirector(User user)
        {
            return _nhqc3sGlobalRoleService
                .GetAll()
                .Any(role => role.UserId == user.Id &&
                role.Role == GlobalRole.Director);
        }

        /// <summary>
        /// Method for checking to see if the given <see cref="User"/> is a <see cref="GlobalRole.DeputyDirector"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> is a <see cref="GlobalRole.DeputyDirector"/>.</returns>
        public bool IsDeputyDirector(User user)
        {
            return _nhqc3sGlobalRoleService
                .GetAll()
                .Any(role => role.UserId == user.Id &&
                role.Role == GlobalRole.DeputyDirector);
        }

        /// <summary>
        /// Method for checking to see if the given <see cref="User"/> is a <see cref="GlobalRole.NationalCoViceChairman"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> is a <see cref="GlobalRole.NationalCoViceChairman"/>.</returns>
        public bool IsNationalCoViceChairman(User user)
        {
            return _nhqc3sGlobalRoleService
                .GetAll()
                .Any(role => role.UserId == user.Id &&
                role.Role == GlobalRole.NationalCoViceChairman);
        }

        /// <summary>
        /// Method for checking to see if the given <see cref="User"/> has the <see cref="GlobalRole.Dgims"/> role.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> has the <see cref="GlobalRole.Dgims"/> role.</returns>
        public bool IsDgims(User user)
        {
            return _nhqc3sGlobalRoleService
                .GetAll()
                .Any(role => role.UserId == user.Id &&
                role.Role == GlobalRole.Dgims);
        }

        /// <summary>
        /// Method for checking to see if the given <see cref="User"/> is the last member of <see cref="GlobalRole.iHubPublishing"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> is the last member of <see cref="GlobalRole.iHubPublishing"/>.</returns>
        public bool IsLastMemberOfIHubPublishing(User user)
        {
            return _nhqc3sGlobalRoleService
                .GetAll()
                .Where(role => role.Role == GlobalRole.iHubPublishing)
                .ToList()
                .Count == 1 &&
                _nhqc3sGlobalRoleService
                .GetAll()
                .Any(role => role.UserId == user.Id &&
                role.Role == GlobalRole.iHubPublishing);
        }
    }
}
