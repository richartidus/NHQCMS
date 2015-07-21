using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;
using System;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using System.Linq;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Returns the error message for a given key.
    /// </summary>
    public static class GetModelStateErrorBasedOnKey
    {
        public static string GetErrorMessageForKey(this ModelStateDictionary dictionary, string key)
        {
            return dictionary[key].Errors.First().ErrorMessage;
        }
    }

    [TestClass]
    public class VotingControllerTests
    {
        private VotingController _controller;
        private IMembershipService _membershipService;
        private IProfileService _profileService;

        private ControllerContext MockControllerContext()
        {
            var mockHttpContext = new Mock<HttpContextBase>();

            var mockCookie = new Cookie()
            {
                Name = "FedAuth",
                Value = "77u/PD94bWwgdmVyc2lvbj0iMS4wIiBlbmNvZGluZz0idXRmLTgiPz48U1A+MCMuZnxleHR8bWFkZGVyc29uajAxLDAjLmZ8ZXh0fG1hZGRlcnNvbmowMSwxMzA2MzYzMTAwNjc2NTAxODAsVHJ1ZSx0NW1RbytsUWRGcHl4RjRBUkRnME9RbWtKbFFEbXFpMnVycTZ5dGt5REp3QmJzL2lWaHRwQXVFSm1TcnR3T0w1YVBrczJ5c2svMDBHUDFldVFWRTVNVU05NHo0bUsyR3orN2ZrQjZRUW9YUkpJN09zdXpSaUs2dlBmVzlydTVGRFpuajRjSzUwN0pEbnkxajAxVHI5a0tBRy83MUVTY2hWdlNvOHVJQ3hkcmxmallERTJiTEJKWUZ0ZkZ0M3JoTlJQNno1dHdkT0t4aE9qNmc3b1NraGxPZm41Q2EyVlJwbXJrNWlJRzBySUZ2RWpEZFZpUFFBWUpNZEMwbDBoTWlBSkF0aUg5OFhqUHQ0Y3BPbTJPRStyWk10em1uZXE2cG1PeUV0d1dNVEY3UmFtaEdZWjB5RC83SFBvalR5cTBtUlBpTWl2SUw3YXRKVjU3ZHkzL1JNY0E9PSxodHRwczovL3Nwc3J2LWJuOjgzL192dGlfYmluL2F1dGhlbnRpY2F0aW9uLmFzbXg8L1NQPg==",
                Domain = "spsrv-bn"
            };

            mockHttpContext.Setup(c => c.Session[SharePointHelper.COOKIE_SESSION_VARIABLE]).Returns(mockCookie);

            ControllerContext controllerContext = new ControllerContext(mockHttpContext.Object, new RouteData(), new Mock<ControllerBase>().Object);

            return controllerContext;
        }

        [TestInitialize]
        public void InitializeObjects()
        {
            var unitOfWork = UnitOfWorkMocker.MockUnitOfWork();

            unitOfWork.RegisterMockRepository(UnitOfWorkMocker.MockGroupSetup().Object)
                .RegisterMockRepository(UnitOfWorkMocker.MockAccountSetup().Object)
                .RegisterMockRepository(UnitOfWorkMocker.MockUserSetup().Object)
                .RegisterMockRepository(UnitOfWorkMocker.MockMeetingSetup().Object)
                .RegisterMockRepository(UnitOfWorkMocker.MockVotingPeriodSetup().Object);


            _membershipService = UnitOfWorkMocker.MockMembershipService().Object;
            _profileService = new Mock<IProfileService>().Object;



            _controller = new VotingController(MockObject.Get<ILogger>(), unitOfWork.Object, _membershipService, _profileService)
            {
                ControllerContext = MockControllerContext()
            };
        }

        [TestMethod]
        public void IndexTest()
        {
            var index = _controller.Index(1) as ViewResult;

            Assert.IsNotNull(index);
            Assert.AreEqual("Index", index.ViewName);
        }

        [TestMethod]
        public void VotingPeriodsIndexTest()
        {
            var view = _controller.VotingPeriodsIndex(1) as ViewResult;

            Assert.IsNotNull(view);

            Assert.AreEqual("VotingPeriodsIndex", view.ViewName);
        }

        [TestMethod]
        public void VotingPeriodDocumentsIndexTest()
        {
            var view = _controller.VotingPeriodDocumentsIndex(1) as ViewResult;

            Assert.IsNotNull(view);
            Assert.AreEqual("VotingPeriodDocumentsIndex", view.ViewName);
        }

        [TestMethod]
        public void VotingResultsTest()
        {
            var view = _controller.VotingResults(1) as ViewResult;
            Assert.IsNotNull(view);
            Assert.AreEqual("VotingResults", view.ViewName);
        }


        /// <summary>
        /// Tests providing a group ID that does not exist to the controller
        /// Expected behaviour is that a HTTP Not Found error is shown
        /// </summary>
        [TestMethod]
        public void VotingResultsNoGroupTest()
        {
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();

            var groupRepo = new Mock<GenericRepository<Group>>();
            groupRepo.Setup(repo => repo.Get(It.IsAny<int>()))
                .Throws(new EntityNotFoundException("Could not find group"));

            mockUnitOfWork.RegisterMockRepository(groupRepo.Object);


            var controller = new VotingController(MockObject.Get<ILogger>(), mockUnitOfWork.Object, _membershipService, _profileService);
            var httpResult = controller.VotingResults(4000) as HttpStatusCodeResult;

            Assert.IsNotNull(httpResult);
            Assert.AreEqual(HttpStatusCode.NotFound, (HttpStatusCode)httpResult.StatusCode);
        }



        [TestMethod]
        public void EditPeriodGetTest()
        {
            var view = _controller.EditPeriod(2) as ViewResult;
            var endDate = DateTime.UtcNow.AddMonths(2);
            Assert.IsNotNull(view);
            Assert.AreEqual("EditPeriod", view.ViewName);

            var model = new VotingPeriodViewModel
            {
                EndDate = endDate,
                Id = 2,
                MeetingId = 2,
                StartDate = DateTime.UtcNow
            };

            view = _controller.EditPeriod(model) as ViewResult;

            Assert.IsNotNull(view);
            Assert.AreEqual("EditPeriod", view.ViewName);
        }

        /// <summary>
        /// When clicking "Cast Vote", ensure that at least one item has a vote selected.
        /// If not, then there should be an error returned to the user.
        /// </summary>
        [TestMethod]
        public void ActiveVotingPeriodIndex_ShouldEnsureThatVotesHaveBeenCasted_ReturnsError()
        {
            var model = new ActiveVotingPeriodViewModel { GroupId = 6 };
            _controller.ActiveVotingPeriodIndex(model);

            var actual = _controller.ViewData.ModelState.GetErrorMessageForKey("noVotesCasted");

            Assert.AreEqual("You must cast votes to be able to proceed", actual);
        }

    }
}
