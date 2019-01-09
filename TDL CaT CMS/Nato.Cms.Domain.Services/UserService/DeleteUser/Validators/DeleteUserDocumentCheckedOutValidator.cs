using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Validator to see if the given user has any documents checked out to them.
    /// </summary>
    public class DeleteUserDocumentCheckedOutValidator : BaseDeleteUserValidator, IDeleteUserValidator, IDeleteUserDocumentCheckedOutValidator
    {
        /// <summary>
        /// The document service to find out what documents are checked out to the user.
        /// </summary>
        private readonly IDocumentService _documentService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentCheckedOutValidator"/> class.
        /// </summary>
        /// <param name="documentService">The document service to find out what documents are checked out to the user.</param>
        public DeleteUserDocumentCheckedOutValidator(IDocumentService documentService)
        {
            _documentService = documentService
                ?? throw new ArgumentNullException(nameof(documentService), "Cannot be null");
        }

        /// <summary>
        /// Method to check and see if the given <see cref="User"/> is valid to be deleted in the case of documents being checked out to them.
        /// </summary>
        /// <param name="user">The user to check.</param>
        /// <returns>True if the user has no documents checked out to them.</returns>
        public override bool CanBeDeleted(User user)
        {
            return _documentService.GetCheckedOutDocumentsForUser(user).Any() == false;
        }
    }
}
