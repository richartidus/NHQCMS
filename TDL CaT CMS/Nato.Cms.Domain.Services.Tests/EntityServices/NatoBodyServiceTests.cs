using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.SharePointServices;
using Nato.Cms.Domain.Workflows.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.EntityServices
{
    /// <summary>
    /// Tests for the <see cref="NatoBodyService"/> class.
    /// </summary>
    [TestClass]
    public class NatoBodyServiceTests
    {
        /// <summary>
        /// Mock Unit of Work for use in tests.
        /// </summary>
        private readonly Mock<UnitOfWork> _mockUnitOfWork = new Mock<UnitOfWork>();

        /// <summary>
        /// Mock repository containing <see cref="NatoBody"/> entities.
        /// </summary>
        private Mock<GenericRepository<NatoBody>> _mockNatoBodyRepo;

        /// <summary>
        /// Mock repsitory containing other <see cref="DocumentOwner"/> entities.
        /// </summary>
        private Mock<GenericRepository<DocumentOwner>> _mockDocumentOwnerRepo;

        /// <summary>
        /// Initializes the test enviornment.
        /// </summary>
        [TestInitialize]
        public void TestInitialize()
        {
            var natoBodies = new List<NatoBody>()
            {
                NatoBodyModels.GetValidNatoBody(1),
                NatoBodyModels.GetValidNatoBody(2),
                NatoBodyModels.GetValidNatoBody(3)
            };

            _mockNatoBodyRepo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<NatoBody>, NatoBody>(natoBodies);
            _mockDocumentOwnerRepo = RepositoryMockingHelpers
                .GetMockedRepositoryWithSamples<GenericRepository<DocumentOwner>, DocumentOwner>(natoBodies);
            _mockUnitOfWork.RegisterMockRepository(_mockNatoBodyRepo.Object);
            _mockUnitOfWork.RegisterMockRepository(_mockDocumentOwnerRepo.Object);
        }

        /// <summary>
        /// Ensures that a <see cref="ArgumentNullException"/> is thrown when null is provided as a <see cref="UnitOfWork"/>
        /// argument to a <see cref="NatoBodyService"/>.
        /// </summary>
        [TestMethod]
        public void NatoBodyService_GivenNullUnitOfwork_ThrowsArgumentNullException()
        {
            try
            {
                var natoBody = new NatoBodyService(null, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
                Assert.Fail($"{nameof(ArgumentNullException)} not thrown.");
            }
            catch (ArgumentNullException exception)
            {
                Assert.AreEqual(exception.ParamName, "unitOfWork");
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown if the <see cref="DocumentOwner.Name"/>
        /// value already exists within the database.
        /// </summary>
        [TestMethod]
        public void Save_GivenExistingName_ThrowsModelInvalidException()
        {
            var natoBodyToSave = new NatoBody("Allied Command Operations");
            var natoBodyService = new NatoBodyService(_mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());

            try
            {
                natoBodyService.Save(natoBodyToSave);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == nameof(natoBodyToSave.Name)));
            }
        }

        /// <summary>
        /// Ensures that a <see cref="ModelInvalidException"/> is thrown if the <see cref="DocumentOwner.Abbreviation"/>
        /// value already exists within the database.
        /// </summary>
        [TestMethod]
        public void Save_GivenExistingAbbreviation_ThrowsModelInvalidException()
        {
            var natoBodyToSave = new NatoBody("Unique Test NATO Body")
            {
                Abbreviation = "ACO"
            };
            var natoBodyService = new NatoBodyService(_mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());

            try
            {
                natoBodyService.Save(natoBodyToSave);
                Assert.Fail($"{nameof(ModelInvalidException)} not thrown.");
            }
            catch (ModelInvalidException exception)
            {
                Assert.IsTrue(exception.ModelErrors.Any(error => error.Key == nameof(natoBodyToSave.Abbreviation)));
            }
        }

        /// <summary>
        /// Ensures that if a <see cref="Nation"/> is considered valid, it is saved successfully.
        /// </summary>
        [TestMethod]
        public void Save_GivenValidNatoBody_SavesNatoBody()
        {
            var natoBodyToSave = new NatoBody("Unique Nato Body")
            {
                Abbreviation = "UNB"
            };

            var natoBodyService = new NatoBodyService(_mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
            natoBodyService.Save(natoBodyToSave);

            _mockNatoBodyRepo.Verify(repo => repo.Save(natoBodyToSave), Times.Once);
        }

        /// <summary>
        /// Ensures that calling the <see cref="BaseDbEntityService{T}"/> method for a <see cref="Nation"/>
        /// successfully updates an existing entity.
        /// </summary>
        [TestMethod]
        public void Save_GivenExistingNatoBody_SavesNatoBody()
        {
            var natoBodyToSave = _mockNatoBodyRepo.Object.Get(1);
            natoBodyToSave.Name = "Unique Test Nation";
            natoBodyToSave.Abbreviation = "UTN";

            var natoBodyService = new NatoBodyService(_mockUnitOfWork.Object, MockObject.Get<ISharePointWebService>(), MockObject.Get<PermissionChecker>());
            natoBodyService.Save(natoBodyToSave);

            _mockNatoBodyRepo.Verify(repo => repo.Save(natoBodyToSave));
        }
    }
}
