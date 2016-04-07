using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.LogServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain.Tests.MockModels;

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

        /// <summary>
        /// Ensures that providing an empty error reference returns no entities.
        /// </summary>
        [TestMethod]
        public void GetLogsByErrorReference_GivenEmptyErrorReference_ReturnsNoEntites()
        {
            var unitOfWork = new Mock<UnitOfWork>();
            var entities = new List<LogEntry>
            {
                LogEntryModels.GetValidLogEntry(1),
                LogEntryModels.GetValidLogEntry(2),
                LogEntryModels.GetValidLogEntry(3)
            };

            var repo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<LogEntry>, LogEntry>(entities);
            unitOfWork.RegisterMockRepository(repo.Object);

            var logService = new LogService(unitOfWork.Object);
            var retrievedLogEntities = logService.GetLogsByErrorReference(string.Empty);
            Assert.IsTrue(retrievedLogEntities.Count() == 0);
        }
    }
}
