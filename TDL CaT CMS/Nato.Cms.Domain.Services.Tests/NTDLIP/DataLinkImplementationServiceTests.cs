using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.NTDLIP;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.NTDLIP
{
    /// <summary>
    /// Unit tests for the <see cref="DataLinkImplementationService"/>.
    /// </summary>
    [TestClass]
    public class DataLinkImplementationServiceTests
    {
        /// <summary>
        /// Gets mock <see cref="UnitOfWork"/> to simulate interactions with the database.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork;

        /// <summary>
        /// Gets mock <see cref="GenericRepository{DataLinkImplementationDetail}"/> to simulate interactions with the database.
        /// </summary>
        private Mock<GenericRepository<DataLinkImplementationDetail>> _mockDataLinkImplementationDetailRepo;

        /// <summary>
        /// The service to test.
        /// </summary>
        private DataLinkImplementationService _dataLinkImplementationService;

        /// <summary>
        /// Ran before each test is executed.
        /// </summary>
        [TestInitialize]
        public void InitializeTests()
        {
            _mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            _mockDataLinkImplementationDetailRepo = UnitOfWorkMocker.MockDataLinkImplementationDetailSetup();
            _mockUnitOfWork.RegisterMockRepository(_mockDataLinkImplementationDetailRepo.Object);
            _dataLinkImplementationService = new DataLinkImplementationService(_mockUnitOfWork.Object);
        }

        /// <summary>
        /// Ensures that when given a valid Id, the <see cref="DataLinkImplementationDetail"/> gets deleted.
        /// </summary>
        [TestMethod]
        public void DeleteDataLinkImplementationDetail_UsingValidId_DeletesDataLinkImplementationDetail()
        {
            const int dataLinkImplementationDetailId = 3;
            _dataLinkImplementationService.Delete(dataLinkImplementationDetailId);
            _mockDataLinkImplementationDetailRepo.Verify(repo => repo.Delete(dataLinkImplementationDetailId));
        }

        /// <summary>
        /// Ensures that when given a valid Id, the <see cref="DataLinkImplementationDetail"/> gets deleted.
        /// </summary>
        [TestMethod]
        public void DeleteDataLinkImplementationDetail_UsingValidModel_DeletesDataLinkImplementationDetail()
        {
            var implementation = new Mock<DataLinkImplementationDetail>();
            _dataLinkImplementationService.Delete(implementation.Object);
            _mockDataLinkImplementationDetailRepo.Verify(repo => repo.Delete(implementation.Object.Id));
        }

    }
}
