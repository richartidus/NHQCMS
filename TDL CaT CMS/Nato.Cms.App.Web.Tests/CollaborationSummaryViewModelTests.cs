using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.Collaborations;
using Nato.Cms.Domain.Models.Collaborations;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Tests for the <see cref="CollaborationSummaryViewModel"/> class.
    /// </summary>
    [TestClass]
    public class CollaborationSummaryViewModelTests
    {
        /// <summary>
        /// Tests that creating a new view model presents the messages in a descending order, ordered by
        /// <see cref="CollaborationMessage.TimeSubmitted"/>.
        /// </summary>
        [TestMethod]
        public void CollaborationSummaryViewModel_GivenCollaboration_AssociatesMessagesInOrder()
        {
            var collaborationMessages = new List<CollaborationMessage>()
            {
                new CollaborationMessage
                {
                    Message = "This is a test collaboration message.",
                    Author = UserModels.GetValidUser(),
                    TimeSubmitted = new DateTime(2016, 01, 01, 10, 30, 0)
                },

               new CollaborationMessage
                {
                    Message = "This is a another test collaboration message.",
                    Author = UserModels.GetValidUser(),
                    TimeSubmitted = new DateTime(2015, 01, 01, 8, 30, 0)
                },

                new CollaborationMessage
                {
                    Message = "This is yet a another test collaboration message.",
                    Author = UserModels.GetValidUser(),
                    TimeSubmitted = new DateTime(2016, 01, 01, 8, 30, 0)
                }
            };

            var collaboration = new DocumentCollaboration(DateTime.UtcNow, RevisionModels.GetValidRevision(), UserModels.GetValidUser())
            {
                CollaborationMessages = collaborationMessages
            };

            var collaborationViewModel = new CollaborationSummaryViewModel(collaboration);
            var expectedCollaborationMessages = collaborationMessages.OrderByDescending(message => message.TimeSubmitted).ToList();
            CollectionAssert.AreEqual(expectedCollaborationMessages, collaborationViewModel.Messages.ToList());
        }
    }
}
