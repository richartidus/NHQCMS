using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Common.Logging;
using NLog;
using Moq;

namespace Nato.Cms.Common.Tests
{
    /// <summary>
    /// Integration tests for the <see cref="NLogProxy"/> class.
    /// </summary>
    [TestClass]
    public class NLogProxy_Tests
    {

        /// <summary>
        /// Ensure a null logger on constructor fails silently
        /// </summary>
        [TestMethod]
        public void NullNLoggerFailsSilently_TesT()
        {
            var logger = new NLogProxy(null);
            logger.Log(null);

        }


    }
}
