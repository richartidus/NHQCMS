using System;
using Nato.Cms.App.Web.Models.DocumentActionComments;
using Nato.Cms.App.Web.Models.Documents;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Builders.DocumentActionComments
{
    /// <summary>
    /// Builder for building a <see cref="DocumentActionComment"/>.
    /// </summary>
    public class DocumentActionCommentDomainModelBuilder
    {
        /// <summary>
        /// Service for interaction with <see cref="ImsDocument"/> entities.
        /// </summary>
        private readonly IImsDocumentService _imsDocumentService;

        /// <summary>
        /// The <see cref="CommentViewModel"/> to build the <see cref="DocumentActionComment"/> with.
        /// </summary>
        private CommentViewModel _viewModel;

        /// <summary>
        /// The <see cref="BreakSilenceViewModel"/> to build the <see cref="DocumentActionComment"/> with.
        /// </summary>
        private BreakSilenceViewModel _breakSilenceViewModel;

        /// <summary>
        /// The author of the <see cref="DocumentActionComment"/>.
        /// </summary>
        private User _author;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentActionCommentDomainModelBuilder"/> class.
        /// </summary>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        public DocumentActionCommentDomainModelBuilder(IImsDocumentService imsDocumentService)
        {
            _imsDocumentService = imsDocumentService
                ?? throw new ArgumentNullException(nameof(imsDocumentService), "Cannot be null.");
        }

        /// <summary>
        /// Method for setting the <see cref="CommentViewModel"/> to build the <see cref="DocumentActionComment"/> with.
        /// </summary>
        /// <param name="viewModel">The <see cref="CommentViewModel"/> to build the <see cref="DocumentActionComment"/> with.</param>
        /// <returns>This builder.</returns>
        public DocumentActionCommentDomainModelBuilder SetViewModel(CommentViewModel viewModel)
        {
            _viewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Method for setting the <see cref="BreakSilenceViewModel"/> to build the <see cref="DocumentActionComment"/> with.
        /// </summary>
        /// <param name="viewModel">The <see cref="BreakSilenceViewModel"/> to build the <see cref="DocumentActionComment"/> with.</param>
        /// <returns>This builder.</returns>
        public DocumentActionCommentDomainModelBuilder SetViewModel(BreakSilenceViewModel viewModel)
        {
            _breakSilenceViewModel = viewModel;
            return this;
        }

        /// <summary>
        /// Method for setting the author of the <see cref="DocumentActionComment"/>.
        /// </summary>
        /// <param name="user">The author of the <see cref="DocumentActionComment"/>.</param>
        /// <returns>This builder.</returns>
        public DocumentActionCommentDomainModelBuilder SetAuthor(User user)
        {
            _author = user;
            return this;
        }

        /// <summary>
        /// Builds the <see cref="DocumentActionComment"/>.
        /// </summary>
        /// <returns>The <see cref="DocumentActionComment"/>.</returns>
        public DocumentActionComment Build()
        {
            Validate();
            var comment = new DocumentActionComment();
            comment.TimeSubmitted = DateTime.UtcNow;
            comment.Document = GetDocumentForComment();

            if (_viewModel == null)
            {
                comment.Author = _author;
                comment.Comment = _breakSilenceViewModel.Comment;
            }
            else if (_breakSilenceViewModel == null)
            {
                comment.Comment = _viewModel.Comment;
                comment.Author = _author;
            }

            return comment;
        }

        /// <summary>
        /// Method for getting the <see cref="ImsDocument"/> that the <see cref="DocumentActionComment"/> is for.
        /// </summary>
        /// <returns>The <see cref="ImsDocument"/> that the <see cref="DocumentActionComment"/> is for.</returns>
        private ImsDocument GetDocumentForComment()
        {
            var document = default(ImsDocument);
            if (_viewModel == null)
            {
                document = _imsDocumentService.Get(_breakSilenceViewModel.DocumentId.Value);
            }
            else
            {
                document = _imsDocumentService.Get(_viewModel.DocumentId.Value);
            }

            return document;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state before building the <see cref="DocumentActionComment"/>.
        /// </summary>
        private void Validate()
        {
            if (_viewModel == null &&
                _breakSilenceViewModel == null)
            {
                throw new ArgumentNullException($"{nameof(_viewModel)} or {nameof(_breakSilenceViewModel)}", "Must be set.");
            }
            else if (_viewModel != null &&
                _breakSilenceViewModel != null)
            {
                throw new BuilderException("Cannot resolve which view model to use.", $"{nameof(_viewModel)} and {nameof(_breakSilenceViewModel)}");
            }

            if (_author == null)
            {
                throw new ArgumentNullException(nameof(_author), "Cannot be null.");
            }
        }
    }
}