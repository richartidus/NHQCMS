using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.Comment;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Builders.Comment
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
        /// The <see cref="List{DocumentActionCommentViewModel}"/> to build and return.
        /// </summary>
        private List<DocumentActionCommentViewModel> _documentComments;

        /// <summary>
        /// The Id of the <see cref="ImsDocument"/> to set on the <see cref="CommentViewModel"/>.
        /// </summary>
        private int _documentId;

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
        /// <param name="documentId">The Id of the <see cref="ImsDocument"/> to get all the <see cref="DocumentActionComment"/> for.</param>
        /// <returns>This builder.</returns>
        public DocumentActionCommentViewModelBuilder GetComments(int documentId)
        {
            _documentId = documentId;
            _documentActionComments = _documentActionCommentService.GetComments(documentId);
            return this;
        }

        /// <summary>
        /// Method for building the <see cref="CommentViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="CommentViewModel"/>.</returns>
        public CommentViewModel Build()
        {
            Validate();
            var commentViewModelBuffer = default(DocumentActionCommentViewModel);
            _documentComments = new List<DocumentActionCommentViewModel>();

            foreach (var comment in _documentActionComments)
            {
                commentViewModelBuffer = new DocumentActionCommentViewModel
                {
                    Id = comment.Id,
                    DocumentId = comment.Document.Id,
                    Comment = comment.Comment,
                    Author = comment.Author,
                    TimeSubmitted = comment.TimeSubmitted
                };

                _documentComments.Add(commentViewModelBuffer);
            }

            _documentComments.OrderBy(x => x.TimeSubmitted);

            _viewModel = new CommentViewModel()
            {
                DocumentId = _documentId,
                DocumentComments = _documentComments,
                OpenForComments = GetDocumentCommentStatus()
            };

            return _viewModel;
        }

        /// <summary>
        /// Method for determining if the <see cref="ImsDocument"/> is open for <see cref="DocumentActionComment"/>.
        /// </summary>
        /// <returns>True or false.</returns>
        private bool GetDocumentCommentStatus()
        {
            var returnResult = false;
            GetDocument();

            if (_imsDocument.ActionType != ImsDocumentActionType.None
                && _imsDocument.EndOfCommentOrSilence > DateTime.UtcNow)
            {
                returnResult = true;
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the <see cref="ImsDocument"/> that the <see cref="DocumentActionComment"/>s will be in the context of.
        /// </summary>
        /// <returns>This builder.</returns>
        private DocumentActionCommentViewModelBuilder GetDocument()
        {
            _imsDocument = _imsDocumentService.Get(_documentId);
            return this;
        }

        /// <summary>
        /// Method for ensuring that the <see cref="DocumentActionCommentViewModelBuilder"/> is in a valid state to build.
        /// </summary>
        private void Validate()
        {
            if (_documentActionComments == null)
            {
                throw new ArgumentNullException(nameof(_documentActionComments), "Cannot be null.");
            }
        }
    }
}