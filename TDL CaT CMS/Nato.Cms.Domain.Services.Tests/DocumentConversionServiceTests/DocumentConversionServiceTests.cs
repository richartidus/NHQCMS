using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests;
using Nato.Cms.Domain.Services.DocConversionService;

namespace Nato.Cms.Domain.Services.Tests.DocumentConversionServiceTests
{
    /// <summary>
    /// Class responsible for testing the <see cref="DocumentConversionService"/> class.
    /// </summary>
    [TestClass]
    public class DocumentConversionServiceTests
    {
        /// <summary>
        /// Unit of work used for testing purposes.
        /// </summary>
        private Mock<UnitOfWork> _mockUnitOfWork;

        /// <summary>
        /// Contains initialization operations for tests.
        /// </summary>
        [TestInitialize]
        public void Initialize()
        {
            _mockUnitOfWork = new Mock<UnitOfWork>();
        }

        /// <summary>
        /// Test creating a new Multi Document Group generates the correct number.
        /// </summary>
        [TestMethod]
        public void ConvertSingleChangeProposaltoMultiGroup_GivenNewMultiLinkGroup_ReturnsCorrectNumber()
        {
            // Declare test variables.
            const int expectedMultiGroupNumber = 51;
            var document = new Mock<Document>();
            var changeProposal = new Mock<ChangeProposal>();
            var newMultiLinkGroup = default(MultiDocumentGroup);
            var revisions = GetTestRevisions();
            var multiLinks = GetTestMultiDocumentGroups();

            // Setup UnitOfWork.
            var changeProposalRepo = new Mock<GenericRepository<ChangeProposal>>();
            var multiDocumentGroupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<MultiDocumentGroup>, MultiDocumentGroup>(multiLinks);
            var documentOwner = new Nation("United Kingdom")
            {
                Abbreviation = "GBR",
                ShortAbbreviation = "GB"
            };
            var custodian = new Account()
            {
                User = new User()
                {
                    FirstName = "John",
                    LastName = "Smith",
                    Nationality = documentOwner
                }
            };
            var configurationItem = new ConfigurationItem("Test Configuration Item", "TCI", documentOwner, custodian);
            configurationItem.Group = GroupModels.GetValidGroup();
            changeProposal.Setup(proposal => proposal.Revisions).Returns(revisions);
            changeProposal.Setup(proposal => proposal.ConfigurationItem).Returns(configurationItem);
            changeProposal.Setup(proposal => proposal.Originator).Returns(new Nation("Test Nation"));
            changeProposalRepo.Setup(repo => repo.Save(It.IsAny<ChangeProposal>())).Callback<ChangeProposal>(cp => cp.Archived = false);
            multiDocumentGroupRepo.Setup(repo => repo.Save(It.IsAny<MultiDocumentGroup>())).Callback<MultiDocumentGroup>(multiLinkGroup => newMultiLinkGroup = multiLinkGroup);
            _mockUnitOfWork.Setup(m => m.GetRepository<MultiDocumentGroup>()).Returns(multiDocumentGroupRepo.Object);
            _mockUnitOfWork.Setup(m => m.GetRepository<ChangeProposal>()).Returns(changeProposalRepo.Object);

            // Declare and use service.
            var conversionService = new DocumentConversionService(_mockUnitOfWork.Object);
            conversionService.ConvertSingleChangeProposalToNewMultiGroup(changeProposal.Object);

            // Assert number is as expected.
            Assert.AreEqual(expectedMultiGroupNumber, newMultiLinkGroup.Number);
        }

        /// <summary>
        /// Test that providing null as a <see cref="ChangeProposal"/> argument throws an <see cref="ArgumentNullException"/>./>
        /// </summary>
        [TestMethod]
        public void ConvertSingleChangeProposalToMultiGroup_GivenNullChangeProposal_ThrowsNullArgumentException()
        {
            try
            {
                var conversionService = new DocumentConversionService(_mockUnitOfWork.Object);
                conversionService.ConvertSingleChangeProposalToNewMultiGroup(null);
                Assert.Fail("Argument Null Exception not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("changeProposal", ex.ParamName);
            }
        }

        /// <summary>
        /// Test that requesting a new <see cref="MultiDocumentGroup"/> associates the group to the <see cref="ChangeProposal"/> provided.
        /// </summary>
        [TestMethod]
        public void ConvertSingleChangeProposalToMultiGroup_GivenNewMultiLinkGroup_AssociatesGroupWithProposal()
        {
            // Declare test variables.
            var changeProposal = new Mock<ChangeProposal>();
            var newMultiLinkGroup = default(MultiDocumentGroup);
            var revisions = GetTestRevisions();
            var multiLinks = GetTestMultiDocumentGroups();

            // Setup UnitOfWork.
            var changeProposalRepo = new Mock<GenericRepository<ChangeProposal>>();
            var multiDocumentGroupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<MultiDocumentGroup>, MultiDocumentGroup>(multiLinks);
            var documentOwner = new Nation("United Kingdom")
            {
                Abbreviation = "GBR",
                ShortAbbreviation = "GB"
            };
            var custodian = new Account()
            {
                User = new User()
                {
                    FirstName = "John",
                    LastName = "Smith",
                    Nationality = documentOwner
                }
            };
            var configurationItem = new ConfigurationItem("Test Configuration Item", "TCI", documentOwner, custodian);
            configurationItem.Group = GroupModels.GetValidGroup();
            changeProposal.Setup(proposal => proposal.Originator).Returns(new Nation("Test Nation"));
            changeProposal.Setup(proposal => proposal.Revisions).Returns(revisions);
            changeProposal.SetupProperty(proposal => proposal.ChangeProposalGroup);
            changeProposal.Setup(proposal => proposal.ConfigurationItem).Returns(configurationItem);
            changeProposalRepo.Setup(repo => repo.Save(It.IsAny<ChangeProposal>())).Callback<ChangeProposal>(cp => changeProposal.Object.ChangeProposalGroup = cp.ChangeProposalGroup);
            multiDocumentGroupRepo.Setup(repo => repo.Save(It.IsAny<MultiDocumentGroup>())).Callback<MultiDocumentGroup>(multiLinkGroup => newMultiLinkGroup = multiLinkGroup);
            _mockUnitOfWork.Setup(m => m.GetRepository<MultiDocumentGroup>()).Returns(multiDocumentGroupRepo.Object);
            _mockUnitOfWork.Setup(m => m.GetRepository<ChangeProposal>()).Returns(changeProposalRepo.Object);

            // Declare and use service.
            var conversionService = new DocumentConversionService(_mockUnitOfWork.Object);
            conversionService.ConvertSingleChangeProposalToNewMultiGroup(changeProposal.Object);

            // Assert group is as expected.
            Assert.AreEqual(newMultiLinkGroup, changeProposal.Object.ChangeProposalGroup);
        }

        /// <summary>
        /// Ensure that if the Change Proposal is null, that a null exception is thrown.
        /// </summary>
        [TestMethod]
        public void ConvertSingleChangeProposalToExistingMultiGroup_OnNullChangeProposal_ThrowsArgumentNullException()
        {
            var documentConversionService = new DocumentConversionService(_mockUnitOfWork.Object);

            try
            {
                documentConversionService.ConvertSingleChangeProposalToExistingMultiGroup(null, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("changeProposal", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensure that the multidocumentgroup is checked for null.
        /// </summary>
        [TestMethod]
        public void ConvertSingleChangeProposalToExistingMultiGroup_OnNullMultiDocumentDroup_ThrowsArgumentNullException()
        {
            var documentConversionService = new DocumentConversionService(_mockUnitOfWork.Object);
            var mockChangeProposal = new Mock<ChangeProposal>();

            try
            {
                documentConversionService.ConvertSingleChangeProposalToExistingMultiGroup(mockChangeProposal.Object, null);
                Assert.Fail($"{nameof(ArgumentNullException)} was not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("multiDocumentGroup", ex.ParamName);
            }
        }

        /// <summary>
        /// Ensure that the Multi Document group is present in the change proposal.
        /// </summary>
        [TestMethod]
        public void ConvertSingleChangeProposalToExistingMultiGroup_GivenMultiDocument_ExistsInChangeProposal()
        {
            // Declare test variables.
            var changeProposal = new Mock<ChangeProposal>();
            var revisions = GetTestRevisions();
            var multiLinkGroup = new MultiDocumentGroup(GroupModels.GetValidGroup(), 123);

            // Setup UnitOfWork.
            var changeProposalRepo = new Mock<GenericRepository<ChangeProposal>>();
            var documentOwner = new Nation("United Kingdom")
            {
                Abbreviation = "GBR",
                ShortAbbreviation = "GB"
            };
            var custodian = new Account()
            {
                User = new User()
                {
                    FirstName = "John",
                    LastName = "Smith",
                    Nationality = documentOwner
                }
            };
            var configurationItem = new ConfigurationItem("Test Configuration Item", "TCI", documentOwner, custodian);
            configurationItem.Group = GroupModels.GetValidGroup();
            changeProposal.Setup(proposal => proposal.Originator).Returns(new Nation("Test Nation"));
            changeProposal.Setup(proposal => proposal.Revisions).Returns(revisions);
            changeProposal.SetupProperty(proposal => proposal.ChangeProposalGroup);
            changeProposal.Setup(proposal => proposal.ConfigurationItem).Returns(configurationItem);
            changeProposalRepo.Setup(repo => repo.Save(It.IsAny<ChangeProposal>())).Callback<ChangeProposal>(cp => changeProposal.Object.ChangeProposalGroup = cp.ChangeProposalGroup);
            _mockUnitOfWork.Setup(m => m.GetRepository<ChangeProposal>()).Returns(changeProposalRepo.Object);

            // Declare and use service.
            var conversionService = new DocumentConversionService(_mockUnitOfWork.Object);
            conversionService.ConvertSingleChangeProposalToExistingMultiGroup(changeProposal.Object, multiLinkGroup);

            // Assert group is as expected.
            Assert.AreEqual(multiLinkGroup.Id, changeProposal.Object.ChangeProposalGroup.Id);
        }

        /// <summary>
        /// Retrieve a list of revisions, used for testing purposes.
        /// </summary>
        /// <returns>A list of test revisions.</returns>
        private List<Revision> GetTestRevisions()
        {
            var revision = RevisionModels.GetValidRevision();
            RevisionModels.SetMockRevisionGroup(revision, new Group("Test Capability Team."));

            var revisions = new List<Revision>()
            {
                revision
            };
            return revisions;
        }

        /// <summary>
        /// Retrieve a list of Multi Document groups.
        /// </summary>
        /// <returns>A list of Multi Document groups.</returns>
        private List<MultiDocumentGroup> GetTestMultiDocumentGroups()
        {
            var group = new Group("Test Team");
            return new List<MultiDocumentGroup>()
            {
                new MultiDocumentGroup(group, 30),
                new MultiDocumentGroup(group, 40),
                new MultiDocumentGroup(group, 50)
            };
        }
    }
}
