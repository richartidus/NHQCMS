using System;
using System.Linq;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Validator to ensure that the <see cref="User"/> being deleted is not an <see cref="DocumentCollaboration.OriginatorUser"/> of any <see cref="DocumentCollaboration"/>.
    /// </summary>
    public class DeleteUserOriginatorOfCollaborationValidator : BaseDeleteUserValidator, IDeleteUserValidator, IDeleteUserOriginatorOfCollaborationValidator
    {
        /// <summary>
        /// Service for interaction with <see cref="DocumentCollaboration"/> entitites.
        /// </summary>
        private readonly IDocumentCollaborationService _collaborationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserOriginatorOfCollaborationValidator"/> class.
        /// </summary>
        /// <param name="collaborationService">Service for interaction with <see cref="DocumentCollaboration"/> entities.</param>
        public DeleteUserOriginatorOfCollaborationValidator(
            IDocumentCollaborationService collaborationService)
        {
            _collaborationService = collaborationService
                ?? throw new ArgumentNullException(nameof(collaborationService), "Cannot be null");
        }

        /// <summary>
        /// Method for checking if the <see cref="User"/> is not <see cref="DocumentCollaboration.OriginatorUser"/> of any <see cref="DocumentCollaboration"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> being deleted.</param>
        /// <returns>Returns true if <see cref="User"/> is not <see cref="DocumentCollaboration.OriginatorUser"/> of any <see cref="DocumentCollaboration"/>.</returns>
        public override bool CanBeDeleted(User user)
        {
            user.EnsureNotNull(nameof(user));
            var isCollaborationOriginator = _collaborationService.GetAll()
                .Where(collaboration => collaboration.OriginatorUser.Id == user.Id)
                .Any();
            return !isCollaborationOriginator;
        }
    }
}
