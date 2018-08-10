using System;
using System.Collections.Generic;
using Nato.Cms.App.Web.Models.DocumentActionComments;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.MockModels
{
    /// <summary>
    /// Class for generating <see cref="DocumentActionCommentViewModel"/>s for use in tests.
    /// </summary>
    public static class DocumentActionCommentViewModelModels
    {
        /// <summary>
        /// Gets a valid <see cref="DocumentActionCommentViewModel"/> for use in tests.
        /// </summary>
        /// <returns>A valid <see cref="DocumentActionCommentViewModel"/> for use in tests.</returns>
        public static DocumentActionCommentViewModel GetDocumentActionCommentViewModel()
        {
            var viewModel = new DocumentActionCommentViewModel()
            {
                Author = UserModels.GetValidUser().DisplayName,
                Comment = "Test comment.",
                TimeSubmitted = DateTime.UtcNow.AddDays(-1)
            };

            return viewModel;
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
    }
}
