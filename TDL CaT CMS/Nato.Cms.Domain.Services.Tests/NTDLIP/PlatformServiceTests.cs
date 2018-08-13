using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.NTDLIP;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.NTDLIP
{
    /// <summary>
    /// Unit tests for the <see cref="PlatformService"/>.
    /// </summary>
    [TestClass]
    public class PlatformServiceTests
    {
        /// <summary>
        /// Gets mock <see cref="UnitOfWork"/> to simulate interactions with the database.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork;

        /// <summary>
        /// Gets mock <see cref="GenericRepository{Platform}"/> to simulate interactions with the database.
        /// </summary>
        private Mock<GenericRepository<Platform>> _mockPlatformRepo;

        /// <summary>
        /// The service to test.
        /// </summary>
        private PlatformService _platformService;

        /// <summary>
        /// Ran before each test is executed.
        /// </summary>
        [TestInitialize]
        public void InitializeTests()
        {
            _mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            _mockPlatformRepo = UnitOfWorkMocker.MockPlatformSetup();
            _platformService = new PlatformService(_mockUnitOfWork.Object);
            _mockUnitOfWork.RegisterMockRepository(_mockPlatformRepo.Object);
        }

        /// <summary>
        /// Ensures that when given a valid Id, the <see cref="Platform"/> gets deleted.
        /// </summary>
        [TestMethod]
        public void DeletePlatform_UsingValidId_DeletesPlatform()
        {
            const int platformId = 657;
            _platformService.Delete(platformId);
            _mockPlatformRepo.Verify(repo => repo.Delete(platformId));
        }

        /// <summary>
        /// Ensures that when given a valid <see cref="Platform"/>, the <see cref="Platform"/> gets deleted.
        /// </summary>
        [TestMethod]
        public void DeletePlatform_UsingValidModel_DeletesPlatform()
        {
            var platform = new Mock<Platform>();
            _platformService.Delete(platform.Object);
            _mockPlatformRepo.Verify(repo => repo.Delete(platform.Object.Id));
        }
    }
}
