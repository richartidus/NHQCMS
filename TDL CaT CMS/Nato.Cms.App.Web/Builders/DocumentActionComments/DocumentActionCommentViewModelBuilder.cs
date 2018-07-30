using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Models.DocumentActionComments;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Builders.DocumentActionComments
{
    /// <summary>
    /// Builder for building a <see cref="DocumentActionCommentViewModel"/>.
    /// </summary>
    public class DocumentActionCommentViewModelBuilder
    {
        /// <summary>
        /// Service for interaction with <see cref="DocumentActionComment"/> entities.
        /// </summary>
        private readonly IDocumentActionCommentService _documentActionCommentService;

        /// <summary>
        /// Service for interaction with <see cref="ImsDocument"/> entities.
        /// </summary>
        private readonly IImsDocumentService _imsDocumentService;

        /// <summary>
        /// The <see cref="List{DocumentActionComment}"/> to build the view model with.
        /// </summary>
        private List<DocumentActionComment> _documentActionComments;

        /// <summary>
        /// The <see cref="ImsDocument"/> that the <see cref="DocumentActionComment"/>s are in context of.
        /// </summary>
        private ImsDocument _imsDocument;

        /// <summary>
        /// The <see cref="CommentViewModel"/> to build and return.
        /// </summary>
        private CommentViewModel _viewModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentActionCommentViewModelBuilder"/> class.
        /// </summary>
        /// <param name="documentActionCommentService">Service for interaction with <see cref="DocumentActionComment"/> entities.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        public DocumentActionCommentViewModelBuilder(
            IDocumentActionCommentService documentActionCommentService,
            IImsDocumentService imsDocumentService)
        {
            _documentActionCommentService = documentActionCommentService
                ?? throw new ArgumentNullException(nameof(documentActionCommentService), "Cannot be null.");
            _imsDocumentService = imsDocumentService
                ?? throw new ArgumentNullException(nameof(imsDocumentService), "Cannot be null.");
        }

        /// <summary>
        /// Method for getting all the <see cref="DocumentActionComment"/>s for the given <see cref="ImsDocument"/> Id.
        /// </summary>
        /// <param name="imsDocument">The <see cref="ImsDocument"/> to get all the <see cref="DocumentActionComment"/> for.</param>
        /// <returns>This builder.</returns>
        public DocumentActionCommentViewModelBuilder SetDocument(ImsDocument imsDocument)
        {
            _imsDocument = imsDocument;
            return this;
        }

        /// <summary>
        /// Method for building the <see cref="CommentViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="CommentViewModel"/>.</returns>
        public CommentViewModel Build()
        {
            Validate();
            GetComments();
            var documentComments = _documentActionComments
                .Select(comment => new DocumentActionCommentViewModel
                {
                    Id = comment.Id,
                    DocumentId = comment.Document.Id,
                    Comment = comment.Comment,
                    Author = comment.Author,
                    TimeSubmitted = comment.TimeSubmitted
                })
                .OrderBy(comment => comment.TimeSubmitted)
                .ToList();

            _viewModel = new CommentViewModel()
            {
                DocumentId = _imsDocument.Id,
                DocumentComments = documentComments,
                OpenForComments = _imsDocument.IsOpenForComments()
            };

            return _viewModel;
        }

        /// <summary>
        /// Method for getting all the <see cref="DocumentActionComment"/>s.
        /// </summary>
        /// <returns>This builder.</returns>
        private DocumentActionCommentViewModelBuilder GetComments()
        {
            _documentActionComments = _documentActionCommentService.GetComments(_imsDocument.Id);
            return this;
        }

        /// <summary>
        /// Method for ensuring that the <see cref="DocumentActionCommentViewModelBuilder"/> is in a valid state to build.
        /// </summary>
        private void Validate()
        {
            if (_imsDocument == null)
            {
                throw new ArgumentNullException(nameof(_imsDocument), "Cannot be null.");
            }
        }
    }
}