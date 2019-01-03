using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices;

namespace Nato.Cms.App.Web.Tests.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Tests for the <see cref="DeleteUserCalendarEventsViewModelBuilder"/>.
    /// </summary>
    [TestClass]
    public class DeleteUserCalendarEventsViewModelBuilderTests
    {
        /// <summary>
        /// Mocked <see cref="ICalendarService"/> to instantiate the <see cref="DeleteUserCalendarEventsViewModelBuilder"/> with.
        /// </summary>
        private Mock<ICalendarService> _mockCalendarService;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockCalendarService = new Mock<ICalendarService>();
        }

        /// <summary>
        /// Ensures that when you instantiate the <see cref="DeleteUserCalendarEventsViewModelBuilder"/>, given null <see cref="ICalendarService"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateBuilder_GivenNullCalendarService_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new DeleteUserCalendarEventsViewModelBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("calendarService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when you call <see cref="DeleteUserCalendarEventsViewModelBuilder.Build"/> without setting the <see cref="User"/>, it throws a <see cref="BuilderException"/>.
        /// </summary>
        [TestMethod]
        public void Build_WithoutSettingUser_ThrowsBuilderException()
        {
            try
            {
                var viewModel = new DeleteUserCalendarEventsViewModelBuilder(_mockCalendarService.Object)
                    .Build();
                Assert.Fail($"{nameof(BuilderException)} was not thrown.");
            }
            catch (BuilderException ex)
            {
                Assert.AreEqual("_user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="DeleteUserCalendarEventsViewModelBuilder.Build"/> and setting the <see cref="User"/>, it sets the <see cref="User"/>.
        /// </summary>
        [TestMethod]
        public void Building_SettingUser_SetsUser()
        {
            var user = UserModels.GetValidUserWithAccount(1);
            var viewModel = new DeleteUserCalendarEventsViewModelBuilder(_mockCalendarService.Object)
                .SetUser(user)
                .Build();
            Assert.AreEqual(user.Id, viewModel.UserId);
        }
    }
}
