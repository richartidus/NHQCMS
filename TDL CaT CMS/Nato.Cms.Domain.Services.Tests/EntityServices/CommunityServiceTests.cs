using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
{
    /// <summary>
    /// Test class for the <see cref="CommunityService"/> class.
    /// </summary>
    [TestClass]
    public class CommunityServiceTests
    {
        /// <summary>
        /// Mock service for use in tests.
        /// </summary>
        private Mock<IReleasabilityService> _releasabilityService;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _releasabilityService = new Mock<IReleasabilityService>();
        }

        /// <summary>
        ///  Ensures that providing null to the constructor throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void CommunityService_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var communityService = new CommunityService(null, _releasabilityService.Object);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("unitOfWork", ex.ParamName);
            }
        }

        /// <summary>
        ///  Ensures that providing null to the constructor throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void CommunityService_GivenNullReleasabilityService_ThrowsArgumentNullException()
        {
            try
            {
                var communityService = new CommunityService(GetTestUnitOfWork().Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("releasabilityService", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when a Save operation is attempted for a Community with an existing <see cref="Community.Abbreviation"/>
        /// in the database, a <see cref="ModelInvalidException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void SaveCommunity_GivenExistingAbbreviation_ThrowsModelInvalidException()
        {
            var mockUnitOfWork = GetTestUnitOfWork();
            var communityToSave = new Community("Unique Community", "ABC", 4);
            var service = new CommunityService(mockUnitOfWork.Object, _releasabilityService.Object);

            try
            {
                service.Save(communityToSave);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == nameof(communityToSave.Abbreviation)));
            }
        }

        /// <summary>
        /// Ensures that when a Save operation is attempted for a Community with an existing <see cref="Community.Abbreviation"/>
        /// in the database, regardless of case sensitivity, a <see cref="ModelInvalidException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void SaveCommunity_GivenExistingAbbreviationCaseIgnore_ThrowsModelInvalidException()
        {
            var mockUnitOfWork = GetTestUnitOfWork();
            var communityToSave = new Community("Unique Community", "aBc", 4);
            var service = new CommunityService(mockUnitOfWork.Object, _releasabilityService.Object);

            try
            {
                service.Save(communityToSave);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == nameof(communityToSave.Abbreviation)));
            }
        }

        /// <summary>
        /// Ensures that when a Save operation is attempted for a Community with an existing <see cref="Community.Name"/>
        /// in the database, a <see cref="ModelInvalidException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void SaveCommunity_GivenExistingName_ThrowsModelInvalidException()
        {
            var mockUnitOfWork = GetTestUnitOfWork();
            var communityToSave = new Community("Example Community 1", "CBA", 4);
            var service = new CommunityService(mockUnitOfWork.Object, _releasabilityService.Object);

            try
            {
                service.Save(communityToSave);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == nameof(communityToSave.Name)));
            }
        }

        /// <summary>
        /// Ensures that when a Save operation is attempted for a Community with an existing <see cref="Community.Name"/>
        /// in the database, regardless of case sensitivity, a <see cref="ModelInvalidException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void SaveCommunity_GivenExistingNameCaseIgnore_ThrowsModelInvalidException()
        {
            var mockUnitOfWork = GetTestUnitOfWork();
            var communityToSave = new Community("eXampLe ComMUnity 2", "CBA", 4);
            var service = new CommunityService(mockUnitOfWork.Object, _releasabilityService.Object);

            try
            {
                service.Save(communityToSave);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == nameof(communityToSave.Name)));
            }
        }

        /// <summary>
        /// Ensures that when a Community is in a valid state and the Save operation is called, the Community is
        /// saved as intended.
        /// </summary>
        [TestMethod]
        public void SaveCommunity_GivenCommunity_SavesCommunity()
        {
            var savedCommunity = default(Community);
            var mockUnitOfWork = GetTestUnitOfWork();
            var communityToSave = new Community("Example Unique Community", "EUC", 4);
            var service = new CommunityService(mockUnitOfWork.Object, _releasabilityService.Object);

            mockUnitOfWork.Setup(unitOfWork => unitOfWork.GetRepository<Community>()
                .Save(It.IsAny<Community>()))
                .Callback<Community>((community) => savedCommunity = community);

            service.Save(communityToSave);

            Assert.AreEqual(communityToSave.Id, savedCommunity.Id);
        }

        /// <summary>
        /// Ensures that when a null Community is provided to the <see cref="BaseDbEntityService{T}.Save(T)"/> method,
        /// a <see cref="ModelInvalidException"/> is thrown.
        /// </summary>
        [TestMethod]
        public void Save_GivenNUll_ThrowsModelInvalidException()
        {
            var mockUnitOfWork = GetTestUnitOfWork();
            var service = new CommunityService(mockUnitOfWork.Object, _releasabilityService.Object);

            try
            {
                service.Save(null);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == "entity"));
            }
        }

        /// <summary>
        /// Create and return a test unit of work for use within tests.
        /// </summary>
        /// <returns>Test unit of work for use within tests.</returns>
        private Mock<UnitOfWork> GetTestUnitOfWork()
        {
            var communities = new List<Community>
            {
                new Community("Example Community 1", "ABB", 1),
                new Community("Example Community 2", "ABC", 2),
                new Community("Example Community 3", "ABD", 3)
            };

            var mockUnitOfWork = new Mock<UnitOfWork>();
            var mockCommunityRepo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<Community>, Community>(communities);
            mockUnitOfWork.RegisterMockRepository(mockCommunityRepo.Object);

            return mockUnitOfWork;
        }
    }
}
