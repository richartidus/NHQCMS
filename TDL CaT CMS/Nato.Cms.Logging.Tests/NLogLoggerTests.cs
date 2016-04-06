using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Nato.Cms.Logging.Tests
{
    /// <summary>
    /// Integration tests for the <see cref="NLogLogger"/> class.
    /// </summary>
    [TestClass]
    public class NLogLoggerTests
    {
        /// <summary>
        /// Test string to use as a log message in tests.
        /// </summary>
        private const string TestLogMessage = "Test log message.";

        /// <summary>
        /// Ensures that <see cref="NLogLogger.Fatal"/> fails silently.
        /// </summary>
        [TestMethod]
        public void Fatal_GivenNoLogger_FailsSilently()
        {
            var proxy = new NLogLogger(null);

            proxy.Fatal(TestLogMessage);
        }

        /// <summary>
        /// Ensures that <see cref="NLogLogger.Error"/> fails silently.
        /// </summary>
        [TestMethod]
        public void Error_GivenNoLogger_FailsSilently()
        {
            var proxy = new NLogLogger(null);

            proxy.Error(TestLogMessage);
        }

        /// <summary>
        /// Ensures that <see cref="NLogLogger.Warn"/> fails silently.
        /// </summary>
        [TestMethod]
        public void Warn_GivenNoLogger_FailsSilently()
        {
            var proxy = new NLogLogger(null);

            proxy.Warn(TestLogMessage);
        }

        /// <summary>
        /// Ensures that <see cref="NLogLogger.Info"/> fails silently.
        /// </summary>
        [TestMethod]
        public void Info_GivenNoLogger_FailsSilently()
        {
            var proxy = new NLogLogger(null);

            proxy.Info(TestLogMessage);
        }

        /// <summary>
        /// Ensures that <see cref="NLogLogger.Debug"/> fails silently.
        /// </summary>
        [TestMethod]
        public void Debug_GivenNoLogger_FailsSilently()
        {
            var proxy = new NLogLogger(null);

            proxy.Debug(TestLogMessage);
        }

        /// <summary>
        /// Ensures that <see cref="NLogLogger.Trace"/> fails silently.
        /// </summary>
        [TestMethod]
        public void Trace_GivenNoLogger_FailsSilently()
        {
            var proxy = new NLogLogger(null);

            proxy.Trace(TestLogMessage);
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
