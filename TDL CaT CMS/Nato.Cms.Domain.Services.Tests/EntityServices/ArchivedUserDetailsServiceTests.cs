using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
{
    /// <summary>
    /// Tests for the <see cref="ArchivedUserDetailsService"/>.
    /// </summary>
    [TestClass]
    public class ArchivedUserDetailsServiceTests
    {
        /// <summary>
        /// The <see cref="ArchivedUserDetailsService"/> to test.
        /// </summary>
        private ArchivedUserDetailsService _serviceToTest;

        /// <summary>
        /// Mock <see cref="UnitOfWork"/> for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork;

        /// <summary>
        /// Mock <see cref="ArchivedUserDetails"/> repository for use in tests.
        /// </summary>
        private Mock<GenericRepository<ArchivedUserDetails>> _mockArchivedUserDetailsRepo;

        /// <summary>
        /// Initializes the tests.
        /// </summary>
        [TestInitialize]
        public void Initialise()
        {
            _mockArchivedUserDetailsRepo = new Mock<GenericRepository<ArchivedUserDetails>>();
            _mockArchivedUserDetailsRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<ArchivedUserDetails>, ArchivedUserDetails>(
                new List<ArchivedUserDetails>()
                {
                    ArchivedUserDetailsModels.GetArchivedUserDetails(1),
                    ArchivedUserDetailsModels.GetArchivedUserDetails(2),
                    ArchivedUserDetailsModels.GetArchivedUserDetails(3)
                });
            _mockUnitOfWork = new Mock<UnitOfWork>();
            _mockUnitOfWork.CallBase = true;
            _mockUnitOfWork.RegisterMockRepository(_mockArchivedUserDetailsRepo.Object);
            _serviceToTest = new ArchivedUserDetailsService(_mockUnitOfWork.Object);
        }

        /// <summary>
        /// Ensures that when instantiating the <see cref="ArchivedUserDetailsService"/> given a null <see cref="UnitOfWork"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void InstantiateService_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var service = new ArchivedUserDetailsService(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("unitOfWork", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="ArchivedUserDetailsService.StoreArchivedUserDetails(User)"/>, given a <see langword="null"/> <see cref="User"/>, it throws an <see cref="ArgumentNullException"/>.
        /// </summary>
        [TestMethod]
        public void StoreArchivedUserDetails_GivenNull_ThrowsArgumentNullException()
        {
            try
            {
                _serviceToTest.StoreArchivedUserDetails(null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("user", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensures that when calling <see cref="ArchivedUserDetailsService.StoreArchivedUserDetails(User)"/> given a <see cref="User"/> that has already had their <see cref="ArchivedUserDetails"/> created. It throws an <see cref="InvalidOperationException"/>.
        /// </summary>
        [TestMethod]
        public void StoreArchivedUserDetails_GivenUserThatAlreadyExists_ThrowsInvalidOperationException()
        {
            try
            {
                _serviceToTest.StoreArchivedUserDetails(UserModels.GetValidUserWithAccount(1));
                Assert.Fail($"{nameof(InvalidOperationException)} was not thrown");
            }
            catch (InvalidOperationException ex)
            {
                Assert.AreEqual("Archived user details already exist in database", ex.Message);
            }
        }
    }
}
