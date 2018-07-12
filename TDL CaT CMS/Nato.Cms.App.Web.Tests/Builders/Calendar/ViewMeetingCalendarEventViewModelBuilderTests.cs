using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Builders.Calendar;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Builders
{
    /// <summary>
    /// Tests for <see cref="ViewMeetingCalendarEventViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class ViewMeetingCalendarEventViewModelBuilderTests
    {
        /// <summary>
        /// The builder to test.
        /// </summary>
        private ViewMeetingCalendarEventViewModelBuilder _builderToTest;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            _builderToTest = new ViewMeetingCalendarEventViewModelBuilder();
        }

        /// <summary>
        /// Ensures that an <see cref="ArgumentNullException"/> gets thrown when given null <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenNullUser_ThrowsArgumentNullException()
        {
            try
            {
                _builderToTest
                    .SetMeeting(MeetingModels.GetValidMeeting())
                    .SetCurrentUser(null)
                    .Build();
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("SetCurrentUser", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that an <see cref="ArgumentNullException"/> gets thrown when given null <see cref="Meeting"/>.
        /// </summary>
        [TestMethod]
        public void Build_GivenNullMeeting_ThrowsArgumentNullException()
        {
            try
            {
                _builderToTest
                    .SetMeeting(null)
                    .SetCurrentUser(UserModels.GetValidUserWithAccount())
                    .Build();
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("SetMeeting", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when given a <see cref="User"/> that is in the same group as the meeting, It will return the view model with CanViewMeeting set to true.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserInMeetingGroup_ReturnsViewModel_WithCanViewSetToTrue()
        {
            var user = UserModels.GetValidUserWithAccount();
            var meeting = MeetingModels.GetValidMeeting();

            var result = _builderToTest
                .SetMeeting(meeting)
                .SetCurrentUser(user)
                .Build();

            Assert.IsTrue(result.CanViewMeeting);
        }

        /// <summary>
        /// Ensures that when given a <see cref="User"/> that isn't in the same group as the meeting, It will return the view model with CanViewMeeting set to False.
        /// </summary>
        [TestMethod]
        public void Build_GivenUserNotInMeetingGroup_ReturnsViewModel_WithCanViewSetToFalse()
        {
            var user = UserModels.GetValidUser(5);
            user.Accounts = new List<Account>();
            user.Accounts.Add(AccountModels.GetValidAccount(AccountRole.User));
            var meeting = new Meeting(1,
                DateTime.UtcNow.AddDays(-1),
                DateTime.UtcNow.AddDays(1),
                GroupModels.GetValidCapabilityTeamGroup(),
                1);
            meeting.Attendees = new List<MeetingAttendee>();
            meeting.Attendees.Add(MeetingModels.GetValidMeetingAttendee());

            var result = _builderToTest
                .SetMeeting(meeting)
                .SetCurrentUser(user)
                .Build();

            Assert.IsFalse(result.CanViewMeeting);
        }
    }
}
