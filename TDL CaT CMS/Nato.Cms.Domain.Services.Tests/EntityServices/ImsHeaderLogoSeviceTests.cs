using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
{
    /// <summary>
    /// Tests for the <see cref="ImsHeaderLogoService"/> class.
    /// </summary>
    [TestClass]
    public class ImsHeaderLogoSeviceTests
    {
        /// <summary>
        /// Mock Unit of Work for use in tests.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork = new Mock<UnitOfWork>();

        /// <summary>
        /// Mock repository containing <see cref="ImsHeaderLogo"/> entities.
        /// </summary>
        private Mock<GenericRepository<ImsHeaderLogo>> _imsHeaderLogoRepo;

        /// <summary>
        /// Intitializes the test enviornment.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            var headerLogos = new List<ImsHeaderLogo>()
            {
                ImsHeaderLogoModels.GetValidImsHeaderLogo(1, "Example Header Logo A"),
                ImsHeaderLogoModels.GetValidImsHeaderLogo(2, "Example Header Logo B"),
                ImsHeaderLogoModels.GetValidImsHeaderLogo(3, "Example Header Logo C")
            };

            _imsHeaderLogoRepo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<ImsHeaderLogo>, ImsHeaderLogo>(headerLogos);
            _mockUnitOfWork.RegisterMockRepository(_imsHeaderLogoRepo.Object);
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown when null is provided for the
        /// unit of work.
        /// </summary>
        [TestMethod]
        public void ImsHeaderLogoService_GivenNullUnitOfWork_ThrowsArgumentNullException()
        {
            try
            {
                var service = new ImsHeaderLogoService(null, MockObject.Get<IImsHeaderLogoFileService>());
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("unitOfWork", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensure that a <see cref="ArgumentNullException"/> is thrown when null is provided for the
        /// file service.
        /// </summary>
        [TestMethod]
        public void ImsHeaderLogoService_GivenNullFileService_ThrowsArgumentNullException()
        {
            try
            {
                var service = new ImsHeaderLogoService(MockObject.Get<UnitOfWork>(), null);
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual("fileService", exception.ParamName);
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ImsHeaderLogo"/> that has an existing <see cref="Releasability.Name"/>
        /// property, causes a <see cref="ModelInvalidException"/> when saved.
        /// </summary>
        [TestMethod]
        public void Save_DuplicateName_ThrowsModelInvalidException()
        {
            TestDuplicateName("Example Header Logo A");
            TestDuplicateName("example HEADER LoGo A");
        }

        /// <summary>
        /// Ensures that attempting to save an entity with the same name, however with the same Id also,
        /// successfully saves the entity.
        /// </summary>
        [TestMethod]
        public void Save_DuplicateNameOnExistingEntity_Saves()
        {
            var imsHeaderService = new ImsHeaderLogoService(_mockUnitOfWork.Object, MockObject.Get<IImsHeaderLogoFileService>());
            var imsHeaderToSave = new ImsHeaderLogo(1)
            {
                DisplayName = "Example Header Logo A",
                ImageFileName = "newFile.png"
            };

            imsHeaderService.Save(imsHeaderToSave);
            _imsHeaderLogoRepo.Verify(repo => repo.Save(imsHeaderToSave), Times.Once);
        }

        /// <summary>
        /// When the <see cref="ImsHeaderLogoService.Create(ImsHeaderLogo, Stream)"/> method is called, ensure that
        /// the <see cref="IImsHeaderLogoFileService.CreateImsHeaderLogo(string, Stream)"/> method is also called.
        /// </summary>
        [TestMethod]
        public void Create_GivenObjects_CallsFileService()
        {
            var imsHeaderLogoFileService = new Mock<IImsHeaderLogoFileService>();
            var imsHeaderService = new ImsHeaderLogoService(_mockUnitOfWork.Object, imsHeaderLogoFileService.Object);
            var headerLogo = ImsHeaderLogoModels.GetValidImsHeaderLogo(1, "Example Logo");
            var imageFile = new Mock<Stream>();

            imsHeaderService.Create(headerLogo, imageFile.Object);

            imsHeaderLogoFileService.Verify(
                service => service.CreateImsHeaderLogo(headerLogo.ImageFileName, imageFile.Object),
                Times.Once);
        }

        /// <summary>
        /// Ensure that if an exception is caused during the create function, the transaction is rolled back.
        /// </summary>
        [TestMethod]
        public void Create_GivenException_RollsBackTransaction()
        {
            var imsHeaderLogoFileService = new Mock<IImsHeaderLogoFileService>();
            var mockTransaction = new Mock<ITransaction>();
            _imsHeaderLogoRepo.Setup(repo => repo.BeginTransaction()).Returns(mockTransaction.Object);
            var imsHeaderService = new ImsHeaderLogoService(_mockUnitOfWork.Object, imsHeaderLogoFileService.Object);
            var headerLogo = ImsHeaderLogoModels.GetValidImsHeaderLogo(1, "Example Logo");
            var imageFile = new Mock<Stream>();

            imsHeaderLogoFileService.Setup(service => service.CreateImsHeaderLogo(It.IsAny<string>(), It.IsAny<Stream>()))
                .Throws(new Exception("Test Exception"));

            try
            {
                imsHeaderService.Create(headerLogo, imageFile.Object);
                Assert.Fail("Exception not thrown.");
            }
            catch (Exception)
            {
                mockTransaction.Verify(transaction => transaction.Rollback(), Times.Once);
            }
        }

        /// <summary>
        /// When the <see cref="ImsHeaderLogoService.Update(ImsHeaderLogo, Stream)"/> method is called, ensure that
        /// the <see cref="IImsHeaderLogoFileService.UpdateImsHeaderLogo(string, Stream)"/> method is also called.
        /// </summary>
        [TestMethod]
        public void Update_GivenObjects_CallsFileService()
        {
            var imsHeaderLogoFileService = new Mock<IImsHeaderLogoFileService>();
            var imsHeaderService = new ImsHeaderLogoService(_mockUnitOfWork.Object, imsHeaderLogoFileService.Object);
            var headerLogo = ImsHeaderLogoModels.GetValidImsHeaderLogo(1, "Example Logo");
            var imageFile = new Mock<Stream>();

            imsHeaderService.Update(headerLogo, imageFile.Object);

            imsHeaderLogoFileService.Verify(
                service => service.UpdateImsHeaderLogo(headerLogo.ImageFileName, imageFile.Object),
                Times.Once);
        }

        /// <summary>
        /// Ensure that if an exception is caused during the update function, the transaction is rolled back.
        /// </summary>
        [TestMethod]
        public void Update_GivenException_RollsBackTransaction()
        {
            var imsHeaderLogoFileService = new Mock<IImsHeaderLogoFileService>();
            var mockTransaction = new Mock<ITransaction>();
            _imsHeaderLogoRepo.Setup(repo => repo.BeginTransaction()).Returns(mockTransaction.Object);
            var imsHeaderService = new ImsHeaderLogoService(_mockUnitOfWork.Object, imsHeaderLogoFileService.Object);
            var headerLogo = ImsHeaderLogoModels.GetValidImsHeaderLogo(1, "Example Logo");
            var imageFile = new Mock<Stream>();

            imsHeaderLogoFileService.Setup(service => service.UpdateImsHeaderLogo(It.IsAny<string>(), It.IsAny<Stream>()))
                .Throws(new Exception("Test Exception"));

            try
            {
                imsHeaderService.Update(headerLogo, imageFile.Object);
                Assert.Fail("Exception not thrown.");
            }
            catch (Exception)
            {
                mockTransaction.Verify(transaction => transaction.Rollback(), Times.Once);
            }
        }

        /// <summary>
        /// Helper method for testing that a <see cref="ModelInvalidException"/> is thrown on duplicate name entry.
        /// </summary>
        /// <param name="name">Name value to test.</param>
        private void TestDuplicateName(string name)
        {
            var imsHeaderService = new ImsHeaderLogoService(_mockUnitOfWork.Object, MockObject.Get<IImsHeaderLogoFileService>());
            var imsHeaderToSave = new ImsHeaderLogo()
            {
                DisplayName = name
            };

            try
            {
                imsHeaderService.Save(imsHeaderToSave);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == nameof(imsHeaderToSave.DisplayName)));
            }
        }
    }
}
