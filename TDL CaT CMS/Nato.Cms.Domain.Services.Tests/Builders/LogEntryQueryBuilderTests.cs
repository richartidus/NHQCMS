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
using Nato.Cms.Models.Domain.Tests.MockModels;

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
        private Mock<UnitOfWork> _unitOfWork = new Mock<UnitOfWork>();

        /// <summary>
        /// Ensure that a <see cref="ArgumentNullException"/> is thrown when null is provided to the builder.
        /// </summary>
        [TestMethod]
        public void LogEntryQueryBuilder_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                var newBuilder = new LogEntryQueryBuilder(null);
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
            var entities = new List<LogEntry>()
            {
                LogEntryModels.GetValidLogEntry(1),
                LogEntryModels.GetValidLogEntry(2),
                LogEntryModels.GetValidLogEntry(3)
            };
            var repository = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<LogEntry>, LogEntry>(entities);
            _unitOfWork.RegisterMockRepository(repository.Object);

            var newBuilder = new LogEntryQueryBuilder(_unitOfWork.Object);
            var entries = newBuilder.Build();

            CollectionAssert.AreEqual(entities, entries.ToList());
        }

    }
}
