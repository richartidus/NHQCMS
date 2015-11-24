using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.Reflection;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using System.Web.Security;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using System.Linq.Expressions;
using Nato.Cms.Data;
using System.Linq;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Tests
{
    [TestClass]
    public class SubmissionsController_Tests
    {
        /// <summary>
        /// A Mocked user to return <see cref="ImsDocument"/> for
        /// </summary>
        /// <returns><see cref="User"/> with Email of example@example.com and AspNetMembershipId of 12341234-1234-1234-1234-123412341234</returns>
        private IEnumerable<User> GetMockedUser()
        {
            var returnValue = new List<User>();

            var user = new User(1234);
            user.Email = "example@example.com";
            user.AspNetMembershipId = new Guid("12341234-1234-1234-1234-123412341234");

            returnValue.Add(user);

            return returnValue;
        }

        /// <summary>
        /// List of <see cref="ImsDocument"/> belonging to the user <see cref="GetMockedUser()"/>
        /// </summary>
        /// <returns>A single document in a list for the given user <see cref="GetMockedUser()"/></returns>
        private List<ImsDocument> GetDocumentsForUser()
        {
            var Ac322Documents = new List<ImsDocument>
            {
                new Ac322Document(
                    2015, 
                    1234, 
                    Ac322DocumentSubType.Notice, 
                    new Community("test community", "tc", 456), 
                    It.IsAny<Group>(), 
                    GetMockedUser().FirstOrDefault(), // Make sure the user is the one used in the test 
                    "test document number base", 
                    It.IsAny<DocumentOwner>(),
                    It.IsAny<DocumentType>(),
                    789
                    )
            };

            foreach (var document in Ac322Documents)
            {
                var revision = document.NewRevision(
                    new Classification("test classification", true),
                    new Releasability("Test Releasability"));
                revision.SetToDraft();
            }

            return Ac322Documents;
        }

        /// <summary>
        /// Get a mocked <see cref="SubmissionsController"/> controller
        /// </summary>
        /// <returns>A Mocked <see cref="SubmissionsController"/></returns>
        private SubmissionsController GetController()
        {
            // The unit of work
            var unitOfWork = UnitOfWorkMocker.MockUnitOfWork();

            // Setup mocking of the membership services
            var mockMembershipService = new Mock<IMembershipService>();
            var mockMembershipUser = new Mock<MembershipUser>();
            mockMembershipUser.SetupGet(x => x.ProviderUserKey).Returns("12341234-1234-1234-1234-123412341234");
            mockMembershipService.Setup(set => set.GetUser()).Returns(mockMembershipUser.Object);

            // Setup mocking for the Ims document repository
            var mockImsDocument = new Mock<GenericRepository<ImsDocument>>();
            mockImsDocument.Setup(ims => ims.Get(It.IsAny<bool>()))
                .Returns(GetDocumentsForUser());

            // Setup mocking for the User repository (used in the GetCurrentUser() call)
            var mockUserRepository = new Mock<GenericRepository<User>>();
            mockUserRepository.Setup(set => set.Get(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<bool>()))
                .Returns(GetMockedUser());

            // Add mock repositories to the unit of work
            unitOfWork.RegisterMockRepository(mockImsDocument.Object);
            unitOfWork.RegisterMockRepository(mockUserRepository.Object);

            return new SubmissionsController(It.IsAny<ILogger>(), unitOfWork.Object, mockMembershipService.Object, MockObject.Get<IProfileService>());
        }

        /// <summary>
        /// Ensure that the document <see cref="GetDocumentsForUser()"/> for user <see cref="GetMockedUser()"/> is returned 
        /// </summary>
        [TestMethod]
        public void DraftSubmissions_ReturnsDraftDocumentsForUser_ContainsCorrectDocuments()
        {
            var controller           = GetController();
            var documentsForTestUser = GetDocumentsForUser();

            var result               = controller.DraftSubmissions() as ViewResult;
            var model                = result.Model as IEnumerable<ImsDocument>;

            Assert.AreEqual(789, model.FirstOrDefault().Id);
        }
    }
}
