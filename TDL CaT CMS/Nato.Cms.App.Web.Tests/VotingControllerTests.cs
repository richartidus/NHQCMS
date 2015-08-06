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
using System.Collections.Generic;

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

        /// <summary>
        /// Provides a view model with the option to specify the vote.
        /// </summary>
        /// <returns></returns>
        private static ActiveVotingPeriodViewModel CreateActiveVotingPeriodViewModel(int vote1, int vote2)
        {
            var model = new ActiveVotingPeriodViewModel 
            { 
                VotedMovementIds = new Dictionary<int, int>(),
                Documents = new Dictionary<int,VotingDocumentData>()
            };

            model.VotedMovementIds.Add(1, vote1);
            model.VotedMovementIds.Add(2, vote2);
            model.Documents.Add(1, new VotingDocumentData());
            model.Documents.Add(2, new VotingDocumentData());
            model.GroupId = 1;
            return model;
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
        /// Simple test.
        /// When clicking "Cast Vote", ensure that at least one item has a vote selected.
        /// If not, then there should be an error returned to the user.
        /// </summary>
        [TestMethod]
        public void SubmitActiveVotingPeriodIndex_ShouldEnsureThatVotesHaveBeenCasted_ReturnsError()
        {
            var model = CreateActiveVotingPeriodViewModel(0, 0); // 0 = no vote casted.
            _controller.SubmitActiveVotingPeriodIndex(model);

            var actual = _controller.ViewData.ModelState.GetErrorMessageForKey("noVotesCasted");

            Assert.AreEqual("You must cast at least 1 vote to continue", actual);
        }


        /// <summary>
        /// Given one of two tests, the no votes casted error should not be thrown.
        /// The test will fail if the model state contains an error with the key noVotesCasted.
        /// </summary>
        [TestMethod]
        public void SubmitActiveVotingPeriodIndex_AllowsPartialVoting_DoesNotHaveNoVotesCastedError()
        {
            var model = CreateActiveVotingPeriodViewModel(0, 2); // 2 = B vote casted.
            _controller.SubmitActiveVotingPeriodIndex(model);
            try
            {
                var actual = _controller.ViewData.ModelState.GetErrorMessageForKey("noVotesCasted");
                Assert.Fail("Votes were casted but the no votes casted error was observed.");
            }
            catch(NullReferenceException)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }

        /// <summary>
        /// Given a list of Change Proposals with votes <see cref="ActiveVotingPeriodViewModel"/>
        /// Return only the Change Proposals with votes.
        /// </summary>
        [TestMethod]
        public void RemoveChangeProposalsWithNoVotes_OnlyShowVotedOnChangeProposals_ReturnsFilterdList()
        {
            // There is only one valid vote here (0 is not a valid vote, but 2 (B) is).
            var model = CreateActiveVotingPeriodViewModel(0, 2);
            var numberOfValidVotes = 1;
            var result = _controller.SubmitActiveVotingPeriodIndex(model) as ViewResult;
            var actual = result.ViewData.Model as ActiveVotingPeriodViewModel;

            Assert.AreEqual(numberOfValidVotes, actual.VotedMovementIds.Count());
        }

        /// <summary>
        /// If there are no documents that can be voted on, and a request is made to make a vote,
        /// then the system should handle this request and return an error to the user.
        /// </summary>
        [TestMethod]
        public void SubmitActiveVotingPeriodIndex_ReturnsErrorOnNoChangeProposals_HandlesNoDocuments()
        {
            var model = new ActiveVotingPeriodViewModel();
            _controller.SubmitActiveVotingPeriodIndex(model);

            var actual = _controller.ViewData.ModelState.GetErrorMessageForKey("noDocuments");

            Assert.AreEqual("There are no documents to vote on", actual);
        }
    }
}
