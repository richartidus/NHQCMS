using System;
using System.Web.Mvc;
using System.Web.Routing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests.Filters
{
    /// <summary>
    /// Tests for the unhandled exception log filter attribute.
    /// </summary>
    [TestClass]
    public class UnhandledExceptionLogFilterAttribute_Tests
    {
        /// <summary>
        /// Exception message to use for mock exceptions.
        /// </summary>
        private const string SampleExceptionMessage = "Test exception message";

        /// <summary>
        /// Stack trace to use for mock exceptions.
        /// </summary>
        private const string SampleExceptionStackTrace = "   at line 10 etc....";

        /// <summary>
        /// Ensures that OnException logs an exception correctly.
        /// </summary>
        [TestMethod]
        public void OnException_Test()
        {
            var mockLogger = new Mock<ILogger>();
            var mockContext = GetMockContextWithException();
            var mockUserRepository = new Mock<GenericRepository<User>>();

            var exceptionFilter = new UnhandledExceptionLogFilterAttribute(mockLogger.Object, mockUserRepository.Object);

            exceptionFilter.OnException(mockContext.Object);

            mockLogger.Verify(logger => logger.LogUnhandledException(It.IsAny<Exception>()));
        }

        /// <summary>
        /// Gets a mock context with a mocked exception in it.
        /// </summary>
        /// <returns>Mock context with exception.</returns>
        private Mock<ExceptionContext> GetMockContextWithException()
        {
            var mockContext = new Mock<ExceptionContext>() { DefaultValue = DefaultValue.Mock };
            mockContext.SetupGet(context => context.Exception.Message).Returns(SampleExceptionMessage);
            mockContext.SetupGet(context => context.Exception.StackTrace).Returns(SampleExceptionStackTrace);

            var mockRequestContext = new Mock<RequestContext>();
            mockRequestContext.SetupGet(requestContext => requestContext.HttpContext.Request.ContentType)
                .Returns("sample_contenttype");
            mockContext.Object.RequestContext = mockRequestContext.Object;

            return mockContext;
        }
    }
}
