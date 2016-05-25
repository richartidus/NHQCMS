using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.Builders;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;
using Nato.Cms.Domain.Models.Tests.MockModels;

namespace Nato.Cms.Domain.Services.Tests.Builders
{
    /// <summary>
    /// Tests for the <see cref="LogEntryQueryBuilder"/> class.
    /// </summary>
    [TestClass]
    public class LogEntryQueryBuilderTests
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
        /// Ensure that a <see cref="ArgumentNullException"/> is thrown when null is provided to the builder.
        /// </summary>
        [TestMethod]
        public void LogEntryQueryBuilder_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var builder = new LogEntryQueryBuilder(null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("unitOfWork", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensure that calling <see cref="LogEntryQueryBuilder.Build"/> without specifying a filter
        /// returns all of the <see cref="LogEntry"/> entities.
        /// </summary>
        [TestMethod]
        public void Build_GivenNoFilters_ReturnsAllEntities()
        {
            var builder = new LogEntryQueryBuilder(_unitOfWork.Object);
            var entries = builder.Build();

            CollectionAssert.AreEqual(_repositoryEntities.ToList(), entries.ToList());
        }

        /// <summary>
        /// Ensure that providing a filter before calling <see cref="LogEntryQueryBuilder.Build"/> filters
        /// the data set as expected.
        /// </summary>
        [TestMethod]
        public void Build_GivenFilters_ReturnsFilteredEntities()
        {
            var filter = new Func<ILogEntry, bool>((logEntry)
                => logEntry.LogType == LogType.Warn);
            var builder = new LogEntryQueryBuilder(_unitOfWork.Object);
            var entries = builder
                .WithFilter(filter)
                .Build();

            var containsOnlyWarnLogEntries = entries.All(logEntry => logEntry.LogType == LogType.Warn);

            Assert.IsTrue(entries.Count() == 3);
            Assert.IsTrue(containsOnlyWarnLogEntries);
        }

        /// <summary>
        /// Ensure that providing an error reference before calling <see cref="LogEntryQueryBuilder.Build"/>
        /// filters the data set as expected.
        /// </summary>
        [TestMethod]
        public void Build_GivenErrorReference_ReturnsFilteredEntities()
        {
            var errorReference = _repositoryEntities.First().ErrorReference;
            var builder = new LogEntryQueryBuilder(_unitOfWork.Object);
            var entries = builder
                .WithErrorReference(errorReference)
                .Build();

            Assert.IsNotNull(entries.SingleOrDefault());
            Assert.AreEqual(errorReference, entries.SingleOrDefault().ErrorReference);
        }

        /// <summary>
        /// Ensure that providing a partial error reference before calling <see cref="LogEntryQueryBuilder"/>
        /// filters the data set as expected.
        /// </summary>
        [TestMethod]
        public void Build_GivenPartialErrorReference_ReturnsFilteredEntities()
        {
            var errorReference = _repositoryEntities.First().ErrorReference.Substring(1, 6);
            var builder = new LogEntryQueryBuilder(_unitOfWork.Object);
            var entries = builder
                .WithErrorReference(errorReference)
                .Build();

            Assert.IsNotNull(entries.SingleOrDefault());
            Assert.IsTrue(entries.SingleOrDefault().ErrorReference.Contains(errorReference));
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
