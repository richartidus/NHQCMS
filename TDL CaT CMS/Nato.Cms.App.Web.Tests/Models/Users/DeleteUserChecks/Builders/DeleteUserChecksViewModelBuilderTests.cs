using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Users;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserChecksViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserChecksViewModelBuilderTests
    {
        /// <summary>
        /// Mock <see cref="IDeleteUserCalendarEventsViewModelBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserCalendarEventsViewModelBuilder> _mockCalendarEventsViewModelBuilder;

        /// <summary>
        /// Mock <see cref="IDeleteUserMeetingAttendeeViewModelBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserMeetingAttendeeViewModelBuilder> _mockMeetingAttendeeViewModelBuilder;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            // Instantiate the builders.
            _mockCalendarEventsViewModelBuilder = new Mock<IDeleteUserCalendarEventsViewModelBuilder>();
            _mockMeetingAttendeeViewModelBuilder = new Mock<IDeleteUserMeetingAttendeeViewModelBuilder>();

            // Setup builder methods.
            _mockCalendarEventsViewModelBuilder.Setup(b => b.SetUser(It.IsAny<User>())).Returns(_mockCalendarEventsViewModelBuilder.Object);
            _mockCalendarEventsViewModelBuilder.Setup(b => b.Build()).Returns(new DeleteUserCalendarEventsViewModel());
            _mockMeetingAttendeeViewModelBuilder.Setup(b => b.SetUser(It.IsAny<User>())).Returns(_mockMeetingAttendeeViewModelBuilder.Object);
            _mockMeetingAttendeeViewModelBuilder.Setup(b => b.Build()).Returns(new DeleteUserMeetingAttendeeViewModel());
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="DeleteUserChecksViewModelBuilder"/> and give it a null <see cref="IDeleteUserLastGroupManagerViewModelBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDeleteUserCalendarEventsViewModelBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserChecksViewModelBuilder(null, _mockMeetingAttendeeViewModelBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("calendarEventsViewModelBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="DeleteUserChecksViewModelBuilder"/> and give it a null <see cref="IDeleteUserMeetingAttendeeViewModelBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDeleteUserMeetingAttendeeViewModelBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserChecksViewModelBuilder(_mockCalendarEventsViewModelBuilder.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("meetingAttendeeViewModelBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserChecksViewModelBuilder.Build"/> without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var viewModel = GetInstantiatedBuilder()
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserChecksViewModelBuilder.Build"/> and setting the <see cref="User"/>, it sets the <see cref="User"/> in the <see cref="DeleteUserChecksViewModel"/>.
        /// </summary>
        [TestMethod]
        public void Build_SettingUser_SetsUser()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .Build();

            Assert.AreEqual(user.Id, viewModel.UserId);
        }

        /// <summary>
        /// Method for instantiating and returning the <see cref="DeleteUserChecksViewModelBuilder"/>.
        /// </summary>
        /// <returns>An instantiated <see cref="DeleteUserChecksViewModelBuilder"/>.</returns>
        private DeleteUserChecksViewModelBuilder GetInstantiatedBuilder()
        {
            return new DeleteUserChecksViewModelBuilder(
                _mockCalendarEventsViewModelBuilder.Object,
                _mockMeetingAttendeeViewModelBuilder.Object);
        }
    }
}
