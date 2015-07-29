using System;
using System.Collections.Generic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Tests.MockRepositories;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Tests.MockModels;
using Nato.Cms.Models.Domain.Tests.Mocks;

namespace Nato.Cms.Domain.Services.Tests.PermissionService
{
    /// <summary>
    /// Service for check permissions between users and documents.
    /// </summary>
    [TestClass]
    public class DocumentPermissionService_Tests
    {
        /// <summary>
        /// Ensures that CheckUserCanView is false when a user is not in the documents group.
        /// </summary>
        [TestMethod]
        public void UserNotInGroupReturnsFalse_Test()
        {
            var document = PaperModels.GetTdlCatWorkingPaper();
            Mock.Get(document).Setup(doc => doc.Revisions).Returns(() =>
            {
                var revision = new Revision(0,
                    new Meeting(0, DateTime.Now.Subtract(new TimeSpan(1, 0, 0)), DateTime.Now,
                        new Group(-1, "Invalid group."), -1), ClassificationModels.GetNatoUnclassified(),
                    ReleasabilityModels.GetEapcAndAustraliaReleasability(), -1) { Status = RevisionStatus.Approved };
                return new List<Revision>{ revision };
            });

            var mockMembershipService = new Mock<IMembershipService>();
            var mockProfileService = new Mock<IProfileService>();
            var mockUnitOfWork = new Mock<UnitOfWork>();
            mockUnitOfWork.Setup(unitOfWork =>
                unitOfWork.GetRepository<Account>()).Returns(MockAccountRepository.GetMockAccountRepository);
            var user = SystemUser.GetByUser(UserModels.GetIndustryUser(), mockMembershipService.Object, mockProfileService.Object, mockUnitOfWork.Object);

            var documentPermissionService = new DocumentPermissionService(document);

            var userCanViewDocument = documentPermissionService.CheckUserCanView(user);

            Assert.IsFalse(userCanViewDocument);
        }

        [TestMethod]
        public void UserNotInReleasabilityReturnsFalse_Test()
        {
            var document = PaperModels.GetTdlCatWorkingPaper();
            document.GetLatestRevision().Releasability = new Releasability("Different releasability", -1);
            var mockMembershipService = new Mock<IMembershipService>();
            var mockProfileService = new Mock<IProfileService>();
            var mockUnitOfWork = new Mock<UnitOfWork>();
            mockUnitOfWork.Setup(unitOfWork =>
                unitOfWork.GetRepository<Account>()).Returns(MockAccountRepository.GetMockAccountRepository);
            var user = SystemUser.GetByUser(UserModels.GetIndustryUser(), mockMembershipService.Object, mockProfileService.Object, mockUnitOfWork.Object);

            var documentPermissionService = new DocumentPermissionService(document);

            var userCanViewDocument = documentPermissionService.CheckUserCanView(user);

            Assert.IsFalse(userCanViewDocument);
        }
    }
}
