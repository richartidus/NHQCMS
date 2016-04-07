using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Builders.BuilderQueries;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.LogServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;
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
        /// Mock unit of work, used to simulate database interaction.
        /// </summary>
        private Mock<UnitOfWork> _unitOfWork;

        /// <summary>
        /// The entities that are returned by the <see cref="_unitOfWork"/>.
        /// </summary>
        private IEnumerable<LogEntry> _repositoryEntities;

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
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that providing an empty error reference returns no entities.
        /// </summary>
        [TestMethod]
        public void GetLogsByErrorReference_GivenEmptyErrorReference_ReturnsNoEntites()
        {
            var logService = new LogService(_unitOfWork.Object);
            var retrievedLogEntities = logService.GetLogsByErrorReference(string.Empty);

            Assert.IsTrue(retrievedLogEntities.Count() == 0);
        }

        /// <summary>
        /// Ensures that providing an error reference to the service returns entities with that error reference.
        /// </summary>
        [TestMethod]
        public void GetLogsByErrorReference_GivenErrorReference_ReturnsEntities()
        {
            var logService = new LogService(_unitOfWork.Object);
            var errorReference = _repositoryEntities.First().ErrorReference;
            var retrievedLogEntities = logService.GetLogsByErrorReference(errorReference);

            Assert.IsTrue(retrievedLogEntities.Count() == 1);
            Assert.AreEqual(errorReference, retrievedLogEntities.First().ErrorReference);
        }

        /// <summary>
        /// Ensures that providing a partial error reference to the service returns entities that
        /// contain the error reference.
        /// </summary>
        [TestMethod]
        public void GetLogsByErrorReference_GivenPartialErrorReference_ReturnsEntities()
        {
            var logService = new LogService(_unitOfWork.Object);
            var errorReference = _repositoryEntities.First().ErrorReference.Substring(1, 8);
            var retrievedLogEntities = logService.GetLogsByErrorReference(errorReference);

            Assert.IsTrue(retrievedLogEntities.Count() == 1);
            Assert.IsTrue(retrievedLogEntities.First().ErrorReference.Contains(errorReference));
        }

        /// <summary>
        /// Ensure that providing a null value for the <see cref="LogService.GetLogsByQuery(ILogEntriesQuery)"/> method
        /// throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void GetLogsByQuery_GivenNullQuery_ThrowsArgumentNullException()
        {
            var logService = new LogService(_unitOfWork.Object);
            try
            {
                var entries = logService.GetLogsByQuery(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("query", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensure that providing a query object filters the log entries as expected.
        /// </summary>
        [TestMethod]
        public void GetLogsByQuery_GivenQuery_FiltersLogEntries()
        {
            var query = new LogEntryQuery()
            {
                Date = DateTime.UtcNow,
                FromTime = DateTime.UtcNow.AddHours(-2).TimeOfDay,
                ToTime = DateTime.UtcNow.AddHours(2).TimeOfDay,
                LogTypes = new List<LogType>()
                {
                    LogType.Warn,
                    LogType.Info
                }
            };

            var logService = new LogService(_unitOfWork.Object);
            var entries = logService.GetLogsByQuery(query);

            var entriesAreCorrectTime = entries.All(entry => entry.Time.TimeOfDay > query.FromTime
            && entry.Time.TimeOfDay < query.ToTime);
            var entriesAreCorrectDate = entries.All(entry => entry.Time.Date == query.Date.Date);
            var entriesAreCorrectLogTypes = entries.All(entry => query.LogTypes.Contains(entry.LogType));

            Assert.IsTrue(entries.Count() == 4);
            Assert.IsTrue(entriesAreCorrectDate);
            Assert.IsTrue(entriesAreCorrectTime);
            Assert.IsTrue(entriesAreCorrectLogTypes);
        }

        /// <summary>
        /// Setup the <see cref="_unitOfWork"/> value at the start of each test.
        /// </summary>
        [TestInitialize]
        public void SetupUnitOfWork()
        {
            _repositoryEntities = new List<LogEntry>()
            {
                LogEntryModels.GetValidLogEntry(1, "Warn", Guid.NewGuid().ToString()),
                LogEntryModels.GetValidLogEntry(2, "Info", Guid.NewGuid().ToString()),
                LogEntryModels.GetValidLogEntry(3, "Error", Guid.NewGuid().ToString()),
                LogEntryModels.GetValidLogEntry(4, "Warn", Guid.NewGuid().ToString()),
                LogEntryModels.GetValidLogEntry(5, "Warn", Guid.NewGuid().ToString())
            };

            var repository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<LogEntry>, LogEntry>(_repositoryEntities);
            _unitOfWork = new Mock<UnitOfWork>();
            _unitOfWork.RegisterMockRepository(repository.Object);
        }
    }
}
