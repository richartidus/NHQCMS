using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Models.Tests.MockModels.DeleteUser;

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
        /// Mock <see cref="IDeleteUserDocumentReviewerViewModelBuilder"/> for use in tests.
        /// </summary>
        private Mock<IDeleteUserDocumentReviewerViewModelBuilder> _mockDocumentReviewerViewModelBuilder;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            // Instantiate the builders.
            _mockCalendarEventsViewModelBuilder = new Mock<IDeleteUserCalendarEventsViewModelBuilder>();
            _mockMeetingAttendeeViewModelBuilder = new Mock<IDeleteUserMeetingAttendeeViewModelBuilder>();
            _mockDocumentReviewerViewModelBuilder = new Mock<IDeleteUserDocumentReviewerViewModelBuilder>();

            // Setup builder methods.
            _mockCalendarEventsViewModelBuilder.Setup(b => b.SetUser(It.IsAny<User>())).Returns(_mockCalendarEventsViewModelBuilder.Object);
            _mockCalendarEventsViewModelBuilder.Setup(b => b.Build()).Returns(new DeleteUserCalendarEventsViewModel());
            _mockMeetingAttendeeViewModelBuilder.Setup(b => b.SetUser(It.IsAny<User>())).Returns(_mockMeetingAttendeeViewModelBuilder.Object);
            _mockMeetingAttendeeViewModelBuilder.Setup(b => b.SetDomainModel(It.IsAny<DeleteUserMeetingAttendeeRequest>())).Returns(_mockMeetingAttendeeViewModelBuilder.Object);
            _mockMeetingAttendeeViewModelBuilder.Setup(b => b.Build()).Returns(DeleteUserModels.GetMeetingAttendeeViewModel());
            _mockDocumentReviewerViewModelBuilder.Setup(b => b.SetDomainModel(It.IsAny<DeleteUserDocumentReviewerRequest>())).Returns(_mockDocumentReviewerViewModelBuilder.Object);
            _mockDocumentReviewerViewModelBuilder.Setup(b => b.Build()).Returns(DeleteUserModels.GetDocumentReviewerViewModel(false));
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="DeleteUserChecksViewModelBuilder"/> and give it a null <see cref="IDeleteUserLastGroupManagerViewModelBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDeleteUserCalendarEventsViewModelBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserChecksViewModelBuilder(
                    null,
                    _mockMeetingAttendeeViewModelBuilder.Object,
                    _mockDocumentReviewerViewModelBuilder.Object);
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
                var builder = new DeleteUserChecksViewModelBuilder(
                    _mockCalendarEventsViewModelBuilder.Object,
                    null,
                    _mockDocumentReviewerViewModelBuilder.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("meetingAttendeeViewModelBuilder", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="DeleteUserChecksViewModelBuilder"/> and give it a null <see cref="IDeleteUserMeetingAttendeeViewModelBuilder"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullIDeleteUserDocumentReviewerViewModelBuilder_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserChecksViewModelBuilder(
                    _mockCalendarEventsViewModelBuilder.Object,
                    _mockMeetingAttendeeViewModelBuilder.Object,
                    null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("documentReviewerViewModelBuilder", ex.ParamName);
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
        /// Ensures that when calling <see cref="DeleteUserChecksViewModelBuilder.Build"/> without setting the <see cref="DeleteUserDocumentReviewerRequest"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingDocumentReviwerDomainModel_ThrowsBuilderException()
        {
            try
            {
                var user = UserModels.GetValidUserWithAccount(1);
                var viewModel = GetInstantiatedBuilder()
                    .SetUser(user)
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_documentReviewerDomainModel", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserChecksViewModelBuilder.Build"/>, without setting the <see cref="DeleteUserMeetingAttendeeRequest"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingMeetingAttendeeDomainModel_ThrowsBuilderException()
        {
            try
            {
                var user = UserModels.GetValidUserWithAccount(1);
                var documentReviewerDomainModel = DeleteUserModels.GetDocumentReviewerRequest();
                var viewModel = GetInstantiatedBuilder()
                    .SetUser(user)
                    .SetDocumentReviewerDomainModel(documentReviewerDomainModel)
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_meetingAttendeeDomainModel", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserChecksViewModelBuilder.Build"/> after calling all the 
        /// </summary>
        [TestMethod]
        public void Build_CallingAllSetMethods_BuildsViewModel()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var documentReviewerDomainModel = DeleteUserModels.GetDocumentReviewerRequest(false);
            var meetingAttendeeDomainModel = DeleteUserModels.GetMeetingAttendeeRequest();
            var viewModel = GetInstantiatedBuilder()
                .SetUser(user)
                .SetDocumentReviewerDomainModel(documentReviewerDomainModel)
                .SetMeetingAttendeeDomainModel(meetingAttendeeDomainModel)
                .Build();

            Assert.AreEqual(user.Id, viewModel.UserId);
            Assert.AreEqual(documentReviewerDomainModel.ReviewLines.Count(), viewModel.DocumentReviewerViewModel.ReviewLines.Count());
            Assert.AreEqual(meetingAttendeeDomainModel.ActiveMeetingsUserIsAttending.Count(), viewModel.MeetingAttendeeViewModel.Meetings.Count());
        }

        /// <summary>
        /// Method for instantiating and returning the <see cref="DeleteUserChecksViewModelBuilder"/>.
        /// </summary>
        /// <returns>An instantiated <see cref="DeleteUserChecksViewModelBuilder"/>.</returns>
        private DeleteUserChecksViewModelBuilder GetInstantiatedBuilder()
        {
            return new DeleteUserChecksViewModelBuilder(
                _mockCalendarEventsViewModelBuilder.Object,
                _mockMeetingAttendeeViewModelBuilder.Object,
                _mockDocumentReviewerViewModelBuilder.Object);
        }
    }
}
