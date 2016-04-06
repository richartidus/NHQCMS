using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Logging;

namespace Nato.Cms.Models.Domain.Tests
{
    /// <summary>
    /// Tests for the <see cref="LogEntry"/> class.
    /// </summary>
    [TestClass]
    public class LogEntryTests
    {
        /// <summary>
        /// Ensure that the correct <see cref="LogType"/> is returned for the <see cref="LogEntry.Level"/>
        /// property.
        /// </summary>
        [TestMethod]
        public void LogType_GivenLevelThatIsImplemented_ReturnsCorrectLogType()
        {
            const string logLevel = "Warn";
            var logEntry = new LogEntry();
            logEntry.Level = logLevel;

            Assert.IsTrue(logEntry.LogType == LogType.Warn);
        }

        /// <summary>
        /// Ensure that if the <see cref="LogEntry.Level"/> property contains a value that is not
        /// implemented by the <see cref="LogType"/> enum, a <see cref="NotImplementedException"/>
        /// is thrown.
        /// </summary>
        [TestMethod]
        public void LogType_GivenLevelThatIsNotImplemented_ThrowsNotImplementedException()
        {
            const string logLevel = "LogTypeNotPresent";
            var logEntry = new LogEntry();
            logEntry.Level = logLevel;

            try
            {
                var logType = logEntry.LogType;
                Assert.Fail($"{nameof(NotImplementedException)} not thrown.");
            }
            catch (NotImplementedException exception)
            {
                Assert.AreEqual($"Log Level Type {logEntry.Level} has not been implemented.", exception.Message);
            }
        }
    }
}
