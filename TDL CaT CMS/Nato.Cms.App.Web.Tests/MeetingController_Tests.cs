using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Web.Mvc;
using System.Web.Security;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Unit tests for the <see cref="Meeting"/> class
    /// </summary>
    [TestClass]
    public class MeetingController_Tests
    {
        /// <summary>
        /// Sample group tests can use
        /// </summary>
        private CapabilityTeam m_SampleGroup { get; set; }

        /// <summary>
        /// Sample host nation for use in tests and by the sample repositories
        /// </summary>
        private Nation m_sampleHostNation { get; set; }

        /// <summary>
        /// Number of times the sample meetings save method was called during the test
        /// </summary>
        private int m_SampleMeetingRepositorySaveCallCount { get; set; }

        private Mock<UnitOfWork> MockRepositoryFacade { get; set; }

        /// <summary>
        /// Mocks various parts of the system used by the tests below.
        /// </summary>
        /// <param name="mockMeetingRepo"></param>
        /// <returns></returns>
        private MeetingController MeetingControllerFactory(Mock<GenericRepository<Meeting>> mockMeetingRepo)
        {
            var mockMembershipService = new Mock<IMembershipService>();
            var mockMembershipUser = new Mock<MembershipUser>();
            mockMembershipUser.SetupGet(x => x.ProviderUserKey).Returns("12341234-1234-1234-1234-123412341234");
            mockMembershipService.Setup(set => set.GetUser()).Returns(mockMembershipUser.Object);

            var meetingToUpdate = new Meeting(
                1,
                DateTime.Parse("17/10/2011"),
                DateTime.Parse("20/10/2011"),
                m_SampleGroup,
                1);
            meetingToUpdate.Status = Cms.Models.Domain.Enums.MeetingStatus.Open;

            var originatorsChoice = new Releasability("Originators Choice", 1);

            var mockReleasability = new Mock<GenericRepository<Releasability>>();
            mockReleasability.Setup(
                s => s.Get(It.IsAny<Expression<Func<Releasability, bool>>>(), It.IsAny<bool>(), It.IsAny<bool>()))
                .Returns(new List<Releasability>() { originatorsChoice });

            mockMeetingRepo.Setup(r => r.Get(It.IsAny<int>()))
                .Returns(meetingToUpdate);

            var agendaReleasability = new AgendaReleasability()
            {
                Meeting = meetingToUpdate,
                Releasability = originatorsChoice
            };

            var mockAgendaReleasability = new Mock<GenericRepository<AgendaReleasability>>();
            mockAgendaReleasability.Setup(
                a => a.Get(It.IsAny<Expression<Func<AgendaReleasability, bool>>>(), It.IsAny<bool>(), It.IsAny<bool>()))
                .Returns(new List<AgendaReleasability> { agendaReleasability });

            var votingPeriod = new VotingPeriod(
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>(),
                It.IsAny<int>());
            votingPeriod.Meeting = meetingToUpdate;

            var mockVotingPeriod = new Mock<GenericRepository<VotingPeriod>>();
            mockVotingPeriod.Setup(
                s => s.Get(It.IsAny<Expression<Func<VotingPeriod, bool>>>(), It.IsAny<bool>(), It.IsAny<bool>()))
                .Returns(new List<VotingPeriod>() { votingPeriod });

            var communities = new List<Community>
            {
                new Community("North Atlantic Treaty Organisation", "NATO", It.IsAny<int>())
            };

            var mockCommunityRepository = new Mock<GenericRepository<Community>>();
            mockCommunityRepository.Setup(
                c => c.Get(It.IsAny<Expression<Func<Community, bool>>>(), It.IsAny<bool>(), It.IsAny<bool>()))
                .Returns(communities);
            mockCommunityRepository.Setup(c => c.Get(It.IsAny<bool>()))
                .Returns(communities);

            var mockGroup = new Mock<GenericRepository<Group>>();
            mockGroup.Setup(s => s.Get(It.IsAny<int>()))
                .Returns(new CapabilityTeam("some cap team group"));

            MockRepositoryFacade.RegisterMockRepository(mockGroup.Object);
            MockRepositoryFacade.RegisterMockRepository(mockMeetingRepo.Object);
            MockRepositoryFacade.RegisterMockRepository(mockReleasability.Object);
            MockRepositoryFacade.RegisterMockRepository(mockVotingPeriod.Object);
            MockRepositoryFacade.RegisterMockRepository(mockAgendaReleasability.Object);
            MockRepositoryFacade.RegisterMockRepository(mockCommunityRepository.Object);
            MockRepositoryFacade.RegisterMockRepository(UnitOfWorkMocker.MockUserSetup().Object);
            var meetingController = new MeetingController(
                MockObject.Get<ILogger>(),
                MockRepositoryFacade.Object,
                mockMembershipService.Object,
                MockObject.Get<IProfileService>());

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref meetingController);

            return meetingController;
        }

        [TestInitialize]
        public void InitaliseTests()
        {
            m_SampleGroup = new CapabilityTeam("TDL CaT", 1);
            m_sampleHostNation = new Nation("United Kingdom", 1) { Abbreviation = "GBR", ShortAbbreviation = "GB" };
            MockRepositoryFacade = UnitOfWorkMocker.MockUnitOfWork();
            PrepareMeetingRepository();
            MockRepositoryFacade.RegisterMockRepository(UnitOfWorkMocker.MockNationSetup().Object);
            MockRepositoryFacade.RegisterMockRepository(UnitOfWorkMocker.MockGroupSetup().Object);
        }

        /// <summary>
        /// Prepares the sample meeting repository
        /// </summary>
        private void PrepareMeetingRepository()
        {
            m_SampleMeetingRepositorySaveCallCount = 0;

            var mockMeeting = UnitOfWorkMocker.MockMeetingSetup();

            mockMeeting.Setup(r => r.Save(It.IsAny<Meeting>()))
                .Callback<Meeting>(m => m_SampleMeetingRepositorySaveCallCount++);

            MockRepositoryFacade.RegisterMockRepository(mockMeeting.Object);
        }

        /// <summary>
        /// Ensure calling New action of controller returns the New view
        /// </summary>
        [TestMethod]
        public void NewActionReturnsNewViewWithAppropriateModel_Test()
        {
            var mockMeetingRepo = UnitOfWorkMocker.MockMeetingSetup();

            var controller = MeetingControllerFactory(mockMeetingRepo);

            var view = controller.New(m_SampleGroup.Id) as ViewResult;
            Assert.IsNotNull(view);
            Assert.AreEqual("New", view.ViewName);

            var viewModel = view.Model as MeetingViewModel;

            Assert.IsNotNull(viewModel);

            var isModelEmpty = viewModel.HostId == null && viewModel.Id == default(int);

            Assert.IsTrue(isModelEmpty);
            Assert.AreEqual(viewModel.GroupId, m_SampleGroup.Id);
            Assert.AreEqual(1, viewModel.Number);
        }

        /// <summary>
        /// Ensure that the new meeting view model is saved to the repository
        /// </summary>
        [TestMethod]
        public void NewActionModelSupplied_Test()
        {
            var viewModel = new MeetingViewModel()
            {
                GroupId = m_SampleGroup.Id,
                Start = DateTime.Parse("13/10/2014"),
                End = DateTime.Parse("17/10/2014")
            };

            var mockMeetingRepo = new Mock<GenericRepository<Meeting>>();

            var controller = MeetingControllerFactory(mockMeetingRepo);
            var returnedAction = controller.New(viewModel);

            Assert.AreEqual(0, m_SampleMeetingRepositorySaveCallCount);
            Assert.IsNotNull(returnedAction as RedirectToRouteResult);
        }

        /// <summary>
        /// Ensure that when a poor view model is passed to the controller it fails validation
        /// </summary>
        [TestMethod]
        public void NewActionFailValidation_Test()
        {
            var viewModel = new MeetingViewModel();

            var mockMeetingRepo = new Mock<GenericRepository<Meeting>>();

            var controller = MeetingControllerFactory(mockMeetingRepo);

            controller.ModelState.AddModelError("test", "test");
            var actionResult = controller.New(viewModel) as ViewResult;

            Assert.IsNotNull(actionResult);
            Assert.AreEqual(actionResult.Model, viewModel);
            Assert.AreEqual(0, m_SampleMeetingRepositorySaveCallCount);
        }

        /// <summary>
        /// Ensure that index action returns a view with appropriate data
        /// </summary>
        [TestMethod]
        public void IndexAction_Test()
        {
            var groupRepo = new Mock<GenericRepository<Group>>();
            groupRepo.Setup(gr => gr.Get(It.IsAny<int>())).Returns(new NhqGroup("Test", 1));
            MockRepositoryFacade.RegisterMockRepository(groupRepo.Object);
            var controller = new MeetingController(
                MockObject.Get<ILogger>(),
                MockRepositoryFacade.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
            var view = controller.Index(1) as ViewResult;

            Assert.IsNotNull(view);
            var model = view.Model as MeetingIndexViewModel;

            Assert.IsNotNull(model);
            Assert.AreEqual(7, model.Meetings.Count());
        }

        /// <summary>
        /// Test to ensure if a meeting does not exist that update action returns bad request status code
        /// </summary>
        [TestMethod]
        public void UpdatingMeetingNotExistRequest()
        {
            var mockMeetingRepo = new Mock<GenericRepository<Meeting>>();
            mockMeetingRepo.Setup(repo => repo.Get(It.IsAny<int>())).Throws<EntityNotFoundException>();
            MockRepositoryFacade.RegisterMockRepository(mockMeetingRepo.Object);
            var controller = new MeetingController(
                MockObject.Get<ILogger>(),
                MockRepositoryFacade.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
            var httpStatusErrorResult = controller.Update(1) as HttpStatusCodeResult;

            Assert.IsNotNull(httpStatusErrorResult);
            Assert.AreEqual(HttpStatusCode.NotFound, (HttpStatusCode)httpStatusErrorResult.StatusCode);
        }

        /// <summary>
        /// Ensure that action to update a meeting with a view model result in a call to the repository and that the view is redirected
        /// </summary>
        [TestMethod]
        public void UpdateNation_Test()
        {
            var mockMeetingRepo = new Mock<GenericRepository<Meeting>>();
            var saveCallCount = 0;
            mockMeetingRepo.Setup(r => r.Save(It.IsAny<Meeting>()))
                .Callback<Meeting>(n => saveCallCount++);

            var viewModel = new MeetingViewModel()
            {
                GroupId = m_SampleGroup.Id,
                Start = DateTime.Parse("13/10/2014"),
                End = DateTime.Parse("17/10/2014"),
                Id = 1
            };

            var controller = MeetingControllerFactory(mockMeetingRepo);

            var result = controller.Update(viewModel) as RedirectToRouteResult;

            Assert.AreEqual(saveCallCount, 1);
        }

        /// <summary>
        /// Ensures that the controller handles models that fail validation correctly
        /// </summary>
        [TestMethod]
        public void UpdateMeetingModelFailsValidation_Test()
        {
            var viewModel = new MeetingViewModel
            {
                HostId = m_sampleHostNation.Id,
                GroupId = m_SampleGroup.Id,
                Start = DateTime.Parse("17/10/2011"),
                End = DateTime.Parse("20/10/2011"),
                Location = "Spain",
                Id = 1
            };
            var mockMeetingRepo = new Mock<GenericRepository<Meeting>>();
            var controller = MeetingControllerFactory(mockMeetingRepo);
            controller.ModelState.AddModelError("test", "test");

            var actionResult = controller.Update(viewModel) as ViewResult;

            Assert.IsNotNull(actionResult);
            Assert.AreEqual(0, m_SampleMeetingRepositorySaveCallCount);
            Assert.AreEqual(actionResult.Model, viewModel);
        }

        /// <summary>
        /// Ensure that  the controller handles an unexcepted exception gracefully
        /// </summary>
        [TestMethod]
        public void UpdateMeetingExceptionThrown_Test()
        {
            var viewModel = new MeetingViewModel
            {
                HostId = m_sampleHostNation.Id,
                GroupId = m_SampleGroup.Id,
                Start = DateTime.Parse("17/10/2011"),
                End = DateTime.Parse("20/10/2011"),
                Location = "Spain",
                Id = 1
            };

            var mockMeetingRepo = new Mock<GenericRepository<Meeting>>();

            var controller = MeetingControllerFactory(mockMeetingRepo);

            var actionResult = controller.Update(viewModel);

            Assert.IsNotNull(actionResult);
        }
    }
}
