using System;
using System.Collections.Generic;
using Nato.Cms.App.Web.Models.Comment;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mocked comments for use in tests.
    /// </summary>
    public static class DocumentActionCommentModels
    {
        /// <summary>
        /// Gets a comment that is considered valid in tests.
        /// </summary>
        /// <param name="id">The Id for the sample object.</param>
        /// <returns>Comment that is valid for tests.</returns>
        public static DocumentActionComment GetValidComment(int id = 1)
        {
            var mockDocumentActionComment = new DocumentActionComment(id)
            {
                Author = UserModels.GetValidUser(),
                Comment = "Test comment.",
                Document = DocumentModels.GetValidImsmDocument(),
                TimeSubmitted = DateTime.UtcNow.AddDays(-1)
            };

            return mockDocumentActionComment;
        }

        /// <summary>
        /// Gets comments that is considered valid in tests.
        /// </summary>
        /// <param name="count">The number of comments to get.</param>
        /// <returns>A list of comments</returns>
        public static List<DocumentActionComment> GetValidComments(int count)
        {
            var comments = new List<DocumentActionComment>();

            for (int i = 0; i < count; i++)
            {
                comments.Add(GetValidComment(i));
            }

            return comments;
        }

        /// <summary>
        /// Gets view models for use in tests.
        /// </summary>
        /// <param name="count">The number of view models to get.</param>
        /// <returns>a <see cref="List{DocumentActionCommentViewModel}"/>s</returns>
        public static List<DocumentActionCommentViewModel> GetDocumentActionCommentViewModels(int count)
        {
            var viewModels = new List<DocumentActionCommentViewModel>();

            for (int i = 0; i < count; i++)
            {
                viewModels.Add(GetDocumentActionCommentViewModel());
            }

            return viewModels;
        }

        /// <summary>
        /// Gets a valid <see cref="DocumentActionCommentViewModel"/> for use in tests.
        /// </summary>
        /// <returns>A <see cref="DocumentActionCommentViewModel"/>.</returns>
        public static DocumentActionCommentViewModel GetDocumentActionCommentViewModel()
        {
            var viewModel = new DocumentActionCommentViewModel()
            {
                Author = UserModels.GetValidUser(),
                Comment = "Test comment.",
                DocumentId = 848,
                TimeSubmitted = DateTime.UtcNow.AddDays(-1)
            };

            return viewModel;
        }
    }
}
