using System;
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
        /// Ensures that an exception is thrown when a user is not in the documents group.
        /// </summary>
        [TestMethod]
        public void UserNotInGroupThrows_Test()
        {
            var document = PaperModels.GetTdlCatWorkingPaper();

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
