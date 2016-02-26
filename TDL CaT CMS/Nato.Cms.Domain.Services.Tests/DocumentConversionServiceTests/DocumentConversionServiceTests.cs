using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Data;
using Nato.Cms.Data.Tests;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocConversionService;
using Nato.Cms.Domain.Services.DocumentService.Enums;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Tests.MockModels;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Nato.Cms.Domain.Services.Tests
{
    /// <summary>
    /// Class responsible for testing the <see cref="DocumentConversionService"/> class.
    /// </summary>
    [TestClass]
    public class DocumentConversionServiceTests
    {
        /// <summary>
        /// Test creating a new Multi Link Group generates the correct number.
        /// </summary>
        [TestMethod]
        public void ConvertSingleChangeProposaltoMultiGroup_GivenNewMultiLinkGroup_ReturnsCorrectNumber()
        {
            // Declare test variables.
            const int expectedMultiGroupNumber = 51;
            var document = new Mock<Document>();
            var changeProposal = new Mock<ChangeProposal>();
            var mockUnitOfWork = new Mock<UnitOfWork>();
            var newMultiLinkGroup = default(MultiDocumentGroup);
            var group = new CapabilityTeam("Test Team");
            var revisions = GetTestRevisions();
            var multiLinks = new List<MultiDocumentGroup>()
            {
                new MultiDocumentGroup(group, 30),
                new MultiDocumentGroup(group, 40),
                new MultiDocumentGroup(group, 50)
            };

            // Setup UnitOfWork.
            var changeProposalRepo = new Mock<GenericRepository<ChangeProposal>>();
            var multiDocumentGroupRepo = RepositoryMockingHelpers.GetMockedRepositoryWithSamples<GenericRepository<MultiDocumentGroup>, MultiDocumentGroup>(multiLinks);
            changeProposal.Setup(proposal => proposal.Revisions).Returns(revisions);
            changeProposalRepo.Setup(repo => repo.Save(It.IsAny<ChangeProposal>())).Callback<ChangeProposal>(cp => cp.Archived = false);
            multiDocumentGroupRepo.Setup(repo => repo.Save(It.IsAny<MultiDocumentGroup>())).Callback<MultiDocumentGroup>(multiLinkGroup => newMultiLinkGroup = multiLinkGroup);
            mockUnitOfWork.Setup(m => m.GetRepository<MultiDocumentGroup>()).Returns(multiDocumentGroupRepo.Object);
            mockUnitOfWork.Setup(m => m.GetRepository<ChangeProposal>()).Returns(changeProposalRepo.Object);

            // Declare and use service.
            var service = new DocumentConversionService(mockUnitOfWork.Object);
            service.ConvertSingleChangeProposalToMultiGroup(ChangeProposalExistingMultiLink.New, changeProposal.Object);

            // Assert number is as expected.
            Assert.AreEqual(expectedMultiGroupNumber, newMultiLinkGroup.Number);
        }

        /// <summary>
        /// Retrieve a list of revisions, used for testing purposes.
        /// </summary>
        /// <returns>A list of test revisions.</returns>
        private List<Revision> GetTestRevisions()
        {
            var revision = RevisionModels.GetValidRevision();
            RevisionModels.SetMockRevisionGroup(revision, new CapabilityTeam("Test Capability Team."));

            var revisions = new List<Revision>()
            {
                revision
            };
            return revisions;
        }
    }
}
