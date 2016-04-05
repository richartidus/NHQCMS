using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Models;
using Nato.Cms.Logging;

namespace Nato.Cms.Common.Tests.Logging
{
    /// <summary>
    /// Integration tests for the <see cref="NLogLogger"/> class.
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
            var proxy = new NLogLogger(null);

            ILogEntry logEntry = new LogEntry
            {
                Message = "Test log entry."
            };

            foreach (var level in Enum.GetValues(typeof(LogType)))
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
            var proxy = new NLogLogger(null);
        }

        /// <summary>
        /// Ensure the internalLogFolder/scope constructor fails silently if null is passed in as the parameters.
        /// </summary>
        [TestMethod]
        public void ConstructorSilentlyFailsWithNullParams_Test()
        {
            var proxy = new NLogLogger(null, null);

            proxy.Fatal("This tests to make sure there are no uncaught exceptions.");
        }
    }
}
