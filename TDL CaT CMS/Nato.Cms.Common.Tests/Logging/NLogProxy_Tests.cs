using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Common.Logging;
using NLog;
using Moq;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Common.Tests
{
    /// <summary>
    /// Integration tests for the <see cref="NLogProxy"/> class.
    /// </summary>
    [TestClass]
    public class NLogProxy_Tests
    {
        /// <summary>
        /// Ensures the log method silently fails.
        /// </summary>
        [TestMethod]
        public void LogSilentlyFails_Test()
        {
            var proxy = new NLogProxy(null);

            var logEntry = new LogEntry
            {
                Message = "Test log entry."
            };

            foreach (var level in Enum.GetValues(typeof(LogEntry.LogType)))
            {
                logEntry.Level = level.ToString();
                proxy.Log(logEntry);
            }
        }

        /// <summary>
        /// Ensure the logger constructor fails silently if null is passed in as the parameter.
        /// </summary>
        [TestMethod]
        public void ConstructorSilentlyFailsOnNullLogger_Test()
        {
            var proxy = new NLogProxy(null);
        }

        /// <summary>
        /// Ensure the internalLogFolder/scope constructor fails silently if null is passed in as the parameters.
        /// </summary>
        [TestMethod]
        public void ConstructorSilentlyFailsWithNullParams_Test()
        {
            var proxy = new NLogProxy(null, null);

            proxy.Fatal("This tests to make sure there are no uncaught exceptions.");
        }
    }
}
