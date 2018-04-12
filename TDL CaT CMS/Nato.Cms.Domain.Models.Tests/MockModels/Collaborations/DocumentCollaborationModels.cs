using System;
using System.Collections.Generic;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.Domain.Models.Tests.MockModels.Collaborations
{
    /// <summary>
    /// Mocked <see cref="DocumentCollaboration"/> models for use in tests.
    /// </summary>
    public static class DocumentCollaborationModels
    {
        /// <summary>
        /// Returns a <see cref="DocumentCollaboration"/> considered valid in tests.
        /// </summary>
        /// <param name="endDate">The End date of the <see cref="DocumentCollaboration"/>.</param>
        /// <param name="id">The id of the collaboration.</param>
        /// <returns>A <see cref="DocumentCollaboration"/> considered valid in tests.</returns>
        public static DocumentCollaboration GetCollaboration(DateTime endDate, int id = 1)
        {
            return GetCollaboration(endDate, RevisionModels.GetValidRevision(), id);
        }

        /// <summary>
        /// Returns a <see cref="DocumentCollaboration"/> considered valid in tests.
        /// </summary>
        /// <param name="endDate">The End date of the <see cref="DocumentCollaboration"/>.</param>
        /// <param name="revision">The revision that the <see cref="DocumentCollaboration"/> is for.</param>
        /// <param name="id">The id of the collaboration.</param>
        /// <returns>A <see cref="DocumentCollaboration"/> considered valid in tests.</returns>
        public static DocumentCollaboration GetCollaboration(DateTime endDate, Revision revision, int id = 1)
        {
            return new DocumentCollaboration(endDate, revision, UserModels.GetValidUser(), id)
            {
                CollaborationMessages = new List<CollaborationMessage>()
                {
                    CollaborationMessageModels.GetCollaborationMessage("Test Message 1"),
                    CollaborationMessageModels.GetCollaborationMessage("Test Message 2"),
                    CollaborationMessageModels.GetCollaborationMessage("Test Message 3"),
                    CollaborationMessageModels.GetCollaborationMessage("Test Message 4")
                }
            };
        }
    }
}
