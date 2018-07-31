using System;
using System.Linq;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Models.DocumentActionComments;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Builders.DocumentActionComments
{
    /// <summary>
    /// Builder for building a <see cref="DocumentActionCommentViewModel"/>.
    /// </summary>
    public class DocumentActionCommentViewModelBuilder
    {
        /// <summary>
        /// The <see cref="ImsDocument"/> that the <see cref="DocumentActionComment"/>s are in context of.
        /// </summary>
        private ImsDocument _imsDocument;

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

            var documentComments = _imsDocument.DocumentComments
                .Select(comment => new DocumentActionCommentViewModel
                {
                    Id = comment.Id,
                    DocumentId = comment.Document.Id,
                    Comment = comment.Comment,
                    Author = comment.Author.DisplayName,
                    TimeSubmitted = comment.TimeSubmitted
                })
                .OrderBy(comment => comment.TimeSubmitted)
                .ToList();

            var viewModel = new CommentViewModel()
            {
                DocumentId = _imsDocument.Id,
                DocumentComments = documentComments,
                OpenForComments = _imsDocument.IsOpenForComments()
            };

            return viewModel;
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
