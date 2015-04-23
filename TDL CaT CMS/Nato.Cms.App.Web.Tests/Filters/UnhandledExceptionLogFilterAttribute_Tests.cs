using System.IO;
using System.Web;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.Common.Logging;
using Nato.Cms.Models.Domain;
using System.Web.Mvc;
using System.Web.Routing;
using System.Web.UI;
using System.Windows.Forms.VisualStyles;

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
        private const string SAMPLE_EXCEPTION_MESSAGE = "Test exception message";

        /// <summary>
        /// Stack trace to use for mock exceptions.
        /// </summary>
        private const string SAMPLE_EXCEPTION_STACK_TRACE = "   at line 10 etc....";

        /// <summary>
        /// Ensures that OnException logs an exception correctly.
        /// </summary>
        [TestMethod]
        public void OnException_Test()
        {
            var passedLogEntry = default(LogEntry);

            var mockLogger = new Mock<ILogger>();
            mockLogger.Setup(logger => logger.Log(It.IsAny<LogEntry>())).Callback<LogEntry>(passedParam => passedLogEntry = passedParam);
            var mockContext = GetMockContextWithException();

            var exceptionFilter = new UnhandledExceptionLogFilterAttribute(mockLogger.Object);

            exceptionFilter.OnException(mockContext.Object);

            Assert.AreEqual(LogEntry.LogType.Fatal.ToString(), passedLogEntry.Level);
            Assert.IsTrue(passedLogEntry.Message.Contains(SAMPLE_EXCEPTION_MESSAGE));
            Assert.IsTrue(passedLogEntry.Message.Contains(SAMPLE_EXCEPTION_STACK_TRACE));
        }

        /// <summary>
        /// Gets a mock context with a mocked exception in it.
        /// </summary>
        /// <returns>Mock context with exception.</returns>
        private Mock<ExceptionContext> GetMockContextWithException()
        {
            var mockContext = new Mock<ExceptionContext>() { DefaultValue = DefaultValue.Mock };
            mockContext.SetupGet(context => context.Exception.Message).Returns(SAMPLE_EXCEPTION_MESSAGE);
            mockContext.SetupGet(context => context.Exception.StackTrace).Returns(SAMPLE_EXCEPTION_STACK_TRACE);

            var mockRequestContext = new Mock<RequestContext>();
            mockRequestContext.SetupGet(requestContext => requestContext.HttpContext.Request.ContentType).Returns("sample_contenttype");
            mockContext.Object.RequestContext = mockRequestContext.Object;

            return mockContext;
        }
    }
}
