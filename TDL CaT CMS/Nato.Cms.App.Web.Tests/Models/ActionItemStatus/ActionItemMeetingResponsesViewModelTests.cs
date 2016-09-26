using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.ActionItemStatusList;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Models.ActionItemStatus
{
    /// <summary>
    /// Tests for the <see cref="ActionItemMeetingResponsesViewModel"/>.
    /// </summary>
    [TestClass]
    public class ActionItemMeetingResponsesViewModelTests
    {
        /// <summary>
        /// Ensures that providing a <see cref="Meeting"/> object associates it to the
        /// <see cref="ActionItemMeetingResponsesViewModel.Meeting"/> property.
        /// </summary>
        [TestMethod]
        public void ActionItemMeetingResponsesViewModel_GivenMeetingNoResponses_AssociatesMeeting()
        {
            var meeting = MeetingModels.GetValidMeeting(1);
            var viewModel = new ActionItemMeetingResponsesViewModel(meeting, new List<ActionItemResponse>());

            Assert.AreEqual(meeting, viewModel.Meeting);
        }

        /// <summary>
        /// When responses are provided, filter down based on the meeting provided.
        /// </summary>
        [TestMethod]
        public void ActionItemMeetingResponsesViewModel_GivenMeetingAndResponses_AssociatesMeeting()
        {
            var meeting = MeetingModels.GetValidMeeting(1);
            var responseForMeeting = new Mock<ActionItemResponse>();
            var responseNotForMeeting = new Mock<ActionItemResponse>();

            responseForMeeting.Setup(response => response.ActionItem.Meeting).Returns(meeting);
            responseNotForMeeting.Setup(response => response.ActionItem.Meeting).Returns(MeetingModels.GetValidMeeting(2));

            var responses = new List<ActionItemResponse>()
            {
                responseForMeeting.Object,
                responseNotForMeeting.Object,
                responseNotForMeeting.Object
            };

            var viewModel = new ActionItemMeetingResponsesViewModel(meeting, responses);

            Assert.IsTrue(viewModel.Responses.All(response => response.Meeting.Id == meeting.Id));
        }
    }
}
