using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Builders;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.SharePointServices.CalendarServices.Builders
{
    [TestClass]
    public class SharePointCalendarEventBuilderTests
    {
        /// <summary>
        /// Mock unit of work for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _unitOfWork;

        /// <summary>
        /// Initialize the enviornment for testing.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            _unitOfWork = UnitOfWorkMocker.MockUnitOfWork();
        }

        /// <summary>
        /// Ensures that a <see cref="BuilderException"/> is thrown if the
        /// <see cref="SharePointCalendarEventBuilder.WithListItem(Microsoft.SharePoint.Client.ListItem)"/>
        /// is not called.
        /// </summary>
        [TestMethod]
        public void Build_WithoutListItem_ThrowsBuilderException()
        {
            var builder = new SharePointCalendarEventBuilder(_unitOfWork.Object);
            try
            {
                var calendarEvent = builder.Build();
                Assert.Fail($"{nameof(BuilderException)} not thrown.");
            }
            catch (BuilderException exception)
            {
                Assert.AreEqual("WithListItem", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown if null is provided
        /// as a constructor argument.
        /// </summary>
        [TestMethod]
        public void SharePointCalendarBuilder_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new SharePointCalendarEventBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }
    }
}
