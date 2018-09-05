using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.PermissionService.Documents;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Builder for building a <see cref="DocumentUnderCommentOrSilenceDisplayViewModel"/>.
    /// </summary>
    public class DocumentUnderCommentOrSilenceDisplayViewModelBuilder
    {
        /// <summary>
        /// Service factory for getting document permission.
        /// </summary>
        private readonly DocumentPermissionServiceFactory _documentPermissionServiceFactory;

        /// <summary>
        /// Service for interaction with <see cref="ImsDocument"/> entities.
        /// </summary>
        private readonly IImsDocumentService _imsDocumentService;

        /// <summary>
        /// The current user to check document viewing permissions for.
        /// </summary>
        private readonly User _currentUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentUnderCommentOrSilenceDisplayViewModelBuilder"/> class.
        /// </summary>
        /// <param name="documentPermissionServiceFactory">Service factory for getting document permissions.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        /// <param name="currentUser">The current user to check document viewing permissions for.</param>
        public DocumentUnderCommentOrSilenceDisplayViewModelBuilder(
            DocumentPermissionServiceFactory documentPermissionServiceFactory,
            IImsDocumentService imsDocumentService,
            User currentUser)
        {
            _documentPermissionServiceFactory = documentPermissionServiceFactory
                ?? throw new ArgumentNullException(nameof(documentPermissionServiceFactory), "Cannot be null");
            _imsDocumentService = imsDocumentService
                ?? throw new ArgumentNullException(nameof(imsDocumentService), "Cannot be null");
            _currentUser = currentUser
                ?? throw new ArgumentNullException(nameof(currentUser), "Cannot be null");
        }

        /// <summary>
        /// Method for building and returning the view model.
        /// </summary>
        /// <returns>A build view model.</returns>
        public IEnumerable<DocumentUnderCommentOrSilenceDisplayViewModel> Build()
        {
            var imsDocuments = GetDocuments();
            var returnResult = new List<DocumentUnderCommentOrSilenceDisplayViewModel>();

            // Check each document to ensure user has permission to view.
            foreach (var document in imsDocuments)
            {
                try
                {
                    var documentPermissionService = _documentPermissionServiceFactory.GetServiceForDocument(document, _currentUser);
                    documentPermissionService.RequireViewDocumentPermission(document);
                    returnResult.Add(new DocumentUnderCommentOrSilenceDisplayViewModel(document));
                }
                catch (MissingPermissionException)
                {
                    // Don't add the document to the result.
                }
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting documents needed to build the view model.
        /// </summary>
        /// <returns>A list of documents.</returns>
        private IEnumerable<ImsDocument> GetDocuments()
        {
            return _imsDocumentService
                .GetAllUnderSilence()
                .ToList(); // Need to ToList because permission checks have their own queries.
        }
    }
}
