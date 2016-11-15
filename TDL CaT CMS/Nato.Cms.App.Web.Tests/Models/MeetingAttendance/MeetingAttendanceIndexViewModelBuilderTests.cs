using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Models.MeetingAttendance;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.App.Web.Tests.Models.MeetingAttendance
{
    /// <summary>
    /// Tests for the <see cref="MeetingAttendanceIndexViewModelBuilder"/> class.
    /// </summary>
    [TestClass]
    public class MeetingAttendanceIndexViewModelBuilderTests
    {
        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is provided
        /// to the constructor.
        /// </summary>
        [TestMethod]
        public void MeetingAttendanceIndexViewModel_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new MeetingAttendanceIndexViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("meetingAttendanceService", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="BuilderException"/> is thrown if no <see cref="User"/> is set
       /// when the <see cref="Meeting"/> is.
        /// </summary>
        [TestMethod]
        public void Build_GivenMeetingButNotUser_ThrowsBuilderException()
        {
            var meeting = MeetingModels.GetValidMeeting();
            var builder = new MeetingAttendanceIndexViewModelBuilder(MockObject.Get<IMeetingAttendanceService>());

            try
            {
                var viewModel = builder.WithMeeting(meeting).Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.AreEqual(nameof(User), exception.ParamName);
            }
        }
    }
}
