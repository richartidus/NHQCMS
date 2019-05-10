using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Validators
{
    /// <summary>
    /// Validator for checking to see if the given <see cref="User"/> is the <see cref="ImsDocument.OriginatingUser"/>.
    /// </summary>
    public class DeleteUserDocumentOriginatorValidator : BaseDeleteUserValidator, IDeleteUserDocumentOriginatorValidator
    {
        /// <summary>
        /// Service for interaction with <see cref="ImsDocument"/> entities.
        /// </summary>
        private readonly IImsDocumentService _imsDocumentService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentOriginatorValidator"/> class.
        /// </summary>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/></param>
        public DeleteUserDocumentOriginatorValidator(
            IImsDocumentService imsDocumentService)
        {
            _imsDocumentService = imsDocumentService
                ?? throw new ArgumentNullException(nameof(imsDocumentService), "Cannot be null");
        }

        /// <summary>
        /// Method for checking to see if the given <see cref="User"/> is the <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to check.</param>
        /// <returns>True if the <see cref="User"/> is not the <see cref="ImsDocument.OriginatingUser"/>.</returns>
        public override bool CanBeDeleted(User user)
        {
            return _imsDocumentService.GetOriginatorUserDocuments(user).Any() == false;
        }
    }
}
