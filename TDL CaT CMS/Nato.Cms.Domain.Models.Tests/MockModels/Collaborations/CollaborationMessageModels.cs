using System;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.Domain.Models.Tests.MockModels
{
    /// <summary>
    /// Mocked <see cref="CollaborationMessage"/> models for using in tests.
    /// </summary>
    public static class CollaborationMessageModels
    {
        /// <summary>
        /// Returns a <see cref="CollaborationMessage"/> considered valid in tests.
        /// </summary>
        /// <param name="message">The message content.</param>
        /// <returns>A <see cref="CollaborationMessage"/> considered valid in tests.</returns>
        public static CollaborationMessage GetCollaborationMessage(string message = "Default Collaboration Messsage")
        {
            var collaborationMessage = new CollaborationMessage();
            collaborationMessage.Message = message;
            collaborationMessage.Author = UserModels.GetValidUser();
            collaborationMessage.TimeSubmitted = DateTime.UtcNow;

            return new CollaborationMessage();
        }
    }
}
