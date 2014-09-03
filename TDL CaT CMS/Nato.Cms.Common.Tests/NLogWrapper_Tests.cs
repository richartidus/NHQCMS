using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Common.Logging;

namespace Nato.Cms.Common.Tests
{
    /// <summary>
    /// Integration tests for the <see cref="NLogProxy"/> class.
    /// </summary>
    [TestClass]
    public class NLogProxy_Tests
    {
        /// <summary>
        /// Ensure a simple log message can be written
        /// </summary>
        [TestMethod]
        public void SimpleLogMessage_Test()
        {
            const string logMessage = "Hello world";
            var logger = new NLogProxy();
            logger.Log(null);
        }


    }
}
