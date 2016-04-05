using System.Collections.Generic;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.Domain.Models;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests.Filters
{
    /// <summary>
    /// Tests for the GlobalActionLogFilterAttribute filter.
    /// </summary>
    [TestClass]
    public class GlobalActionLogFilterAttribute_Tests
    {
        /// <summary>
        /// Name of a controller to use in tests.
        /// </summary>
        private const string SAMPLE_CONTROLLER_NAME = "TestController";

        /// <summary>
        /// Name of a action to use in tests.
        /// </summary>
        private const string SAMPLE_ACTION_NAME = "TestAction";

        /// <summary>
        /// Ensures OnActionExecuting events are logged correctly.
        /// </summary>
        [TestMethod]
        public void OnActionExecuting_Test()
        {
            var passedLogEntry = default(LogEntry);

            var mockLogger = new Mock<ILogger>();
            mockLogger.Setup(logger => logger.Log(It.IsAny<ILogEntry>()))
                .Callback<LogEntry>(passedParam => passedLogEntry = passedParam);
            var mockContext = GetMockedContext<ActionExecutingContext>();
            var logFilter = new GlobalActionLogFilterAttribute(mockLogger.Object);

            logFilter.OnActionExecuting(mockContext.Object);

            AssertLogEntryIsCorrect(passedLogEntry, "OnActionExecuting");
        }

        /// <summary>
        /// Ensures OnActionExecuted events are logged correctly.
        /// </summary>
        [TestMethod]
        public void OnActionExecuted_Test()
        {
            var passedLogEntry = default(LogEntry);

            var mockLogger = new Mock<ILogger>();
            mockLogger.Setup(logger => logger.Log(It.IsAny<ILogEntry>()))
                .Callback<LogEntry>(passedParam => passedLogEntry = passedParam);
            var mockContext = GetMockedContext<ActionExecutedContext>();
            var logFilter = new GlobalActionLogFilterAttribute(mockLogger.Object);

            logFilter.OnActionExecuted(mockContext.Object);

            AssertLogEntryIsCorrect(passedLogEntry, "OnActionExecuted");
        }

        /// <summary>
        /// Ensures OnActionExecuted events are logged correctly.
        /// </summary>
        [TestMethod]
        public void OnResultExecuting_Test()
        {
            var passedLogEntry = default(LogEntry);

            var mockLogger = new Mock<ILogger>();
            mockLogger.Setup(logger => logger.Log(It.IsAny<ILogEntry>()))
                .Callback<LogEntry>(passedParam => passedLogEntry = passedParam);
            var mockContext = GetMockedContext<ResultExecutingContext>();
            var logFilter = new GlobalActionLogFilterAttribute(mockLogger.Object);

            logFilter.OnResultExecuting(mockContext.Object);

            AssertLogEntryIsCorrect(passedLogEntry, "OnResultExecuting");
        }

        /// <summary>
        /// Ensures OnActionExecuted events are logged correctly.
        /// </summary>
        [TestMethod]
        public void OnResultExecuted_Test()
        {
            var passedLogEntry = default(LogEntry);

            var mockLogger = new Mock<ILogger>();
            mockLogger.Setup(logger => logger.Log(It.IsAny<ILogEntry>()))
                .Callback<LogEntry>(passedParam => passedLogEntry = passedParam);
            var mockContext = GetMockedContext<ResultExecutedContext>();
            var logFilter = new GlobalActionLogFilterAttribute(mockLogger.Object);

            logFilter.OnResultExecuted(mockContext.Object);

            AssertLogEntryIsCorrect(passedLogEntry, "OnResultExecuted");
        }

        /// <summary>
        /// Asserts that a log message is in the correct format and has the correct level.
        /// </summary>
        /// <param name="entry">The log entry to check.</param>
        /// <param name="expectedMethod">The method name that should be in the log message.</param>
        private void AssertLogEntryIsCorrect(LogEntry entry, string expectedMethod)
        {
            Assert.AreEqual(LogType.Trace.ToString(), entry.Level);

            var logMessage = LogMessageToDictionary(entry.Message);
            Assert.AreEqual(SAMPLE_CONTROLLER_NAME, logMessage["Controller"]);
            Assert.AreEqual(SAMPLE_ACTION_NAME, logMessage["Action"]);
            Assert.AreEqual(expectedMethod, logMessage["Method"]);
        }

        /// <summary>
        /// Splits a log message into a dictionary of key pairs.
        /// </summary>
        /// <param name="logMessage">The log message to split.</param>
        /// <returns>Dictionary of key pairs.</returns>
        private Dictionary<string, string> LogMessageToDictionary(string logMessage)
        {
            var keyPairs = new Dictionary<string, string>();

            logMessage = RemoveWhiteSpaceFromSeperators(logMessage);
            var elements = MessageElementsToArray(logMessage);

            foreach (var element in elements)
            {
                var keyPairArray = ElementToArray(element);
                keyPairs.Add(keyPairArray[0], keyPairArray[1]);
            }

            return keyPairs;
        }

        /// <summary>
        /// Splits a key pair string into an array with one element containing the key and another containing the value.
        /// </summary>
        /// <param name="keyPairElement">The key pair string to split.</param>
        /// <returns>Array containing the key at [0] and the value at [1].</returns>
        private string[] ElementToArray(string keyPairElement)
        {
            return keyPairElement.Split(':');
        }

        /// <summary>
        /// Splits a log message into a string array. Each string in the array contains a key pair separated by a colon.
        /// </summary>
        /// <param name="logMessage">The log message to split.</param>
        /// <returns>Array of log elements.</returns>
        private string[] MessageElementsToArray(string logMessage)
        {
            return logMessage.Split('|');
        }

        /// <summary>
        /// Removes whitespace from around log message separation characters.
        /// </summary>
        /// <param name="logMessage">The log message to process.</param>
        /// <returns>Passed string white whitespace removed from around separation characters.</returns>
        private string RemoveWhiteSpaceFromSeperators(string logMessage)
        {
            return logMessage.Replace(" | ", "|").Replace(": ", ":");
        }

        /// <summary>
        /// Gets a mocked controller context with test route data.
        /// </summary>
        /// <typeparam name="T">The type of context to mock.</typeparam>
        /// <returns>Moq object with context containing route data.</returns>
        private Mock<T> GetMockedContext<T>()
            where T : ControllerContext
        {
            var mockContext = new Mock<T>() { DefaultValue = DefaultValue.Mock };
            mockContext.Object.RouteData.Values["controller"] = SAMPLE_CONTROLLER_NAME;
            mockContext.Object.RouteData.Values["action"] = SAMPLE_ACTION_NAME;

            return mockContext;
        }
    }
}
