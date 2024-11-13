using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.BackgroundTasks;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Validator to see if the given <see cref="User"/> has any <see cref="Document"/>(s) checked out to them.
    /// </summary>
    public class DeleteUserDocumentCheckedOutValidator : BaseDeleteUserValidator, IDeleteUserValidator, IDeleteUserDocumentCheckedOutValidator
    {
        /// <summary>
        /// The <see cref="IDocumentService"/> to find out what <see cref="Document"/>(s) are checked out to the <see cref="User"/>.
        /// </summary>
        private readonly IDocumentService _documentService;

        /// <summary>
        /// Pipeline to the <see cref="IUserBackgroundTaskService"/>.
        /// </summary>
        private readonly IUserBackgroundTaskService _userBackgroundTaskService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentCheckedOutValidator"/> class.
        /// </summary>
        /// <param name="documentService">The <see cref="IDocumentService"/> to find out what <see cref="Document"/>(s) are checked out to the <see cref="User"/>.</param>
        /// <param name="userBackgroundTaskService">The <see cref="IUserBackgroundTaskService"/> for the <see cref="User"/> being deleted.</param>
        public DeleteUserDocumentCheckedOutValidator(IDocumentService documentService, IUserBackgroundTaskService userBackgroundTaskService)
        {
            _documentService = documentService
                ?? throw new ArgumentNullException(nameof(documentService), "Cannot be null");
            _userBackgroundTaskService = userBackgroundTaskService
                ?? throw new ArgumentNullException(nameof(userBackgroundTaskService), "Cannot be null");
        }

        /// <summary>
        /// Method to check and see if the given <see cref="User"/> is valid to be deleted in the case of <see cref="Document"/>(s) being checked out to them.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> has no <see cref="Document"/>(s) checked out to them.</returns>
        public override bool CanBeDeleted(User user)
        {
            return _userBackgroundTaskService.GetBackgroundTaskForUser(user).CheckedOutDocuments.Where(d => d.Archived == false).Any() == false;
        }
    }
}
