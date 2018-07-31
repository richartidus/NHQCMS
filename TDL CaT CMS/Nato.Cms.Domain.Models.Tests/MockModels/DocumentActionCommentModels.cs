using System;
using System.Collections.Generic;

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
    }
}
