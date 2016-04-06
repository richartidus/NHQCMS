using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.LogServices;

namespace Nato.Cms.Domain.Services.Tests.LogServices
{
    /// <summary>
    /// Tests for the <see cref="LogService"/> class.
    /// </summary>
    [TestClass]
    public class LogServiceTests
    {
        /// <summary>
        /// Ensures that an <see cref="ArgumentNullException"/> is thrown when a null <see cref="UnitOfWork"/>
        /// is provided as a constructor argument.
        /// </summary>
        [TestMethod]
        public void LogService_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var logService = new LogService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("unitOfWork", ex.ParamName);
            }
        }
    }
}
