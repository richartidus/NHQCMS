using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.App.Web.Models.Meetings;
using Nato.Cms.App.Web.Tests.Helpers;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.MeetingServices.Interface;
using Nato.Cms.Domain.Workflows.Tests.Mocks;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Tests.Controllers
{
    /// <summary>
    /// Unit tests for the <see cref="Meeting"/> class
    /// </summary>
    [TestClass]
    public class MeetingControllerTests
    {
        /// <summary>
        /// Sample group tests can use
        /// </summary>
        private Group m_SampleGroup { get; set; }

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
        /// Model used as releasability in meeting view models.
        /// </summary>
        private ReleasabilityEditorModel _releasabilityEditorModel;

        /// <summary>
        /// Builder for building a <see cref="ClassificationEditorModel"/>.
        /// </summary>
        private ClassificationEditorModelBuilder _classificationEditorModelBuilder;

        [TestInitialize]
        public void InitaliseTests()
        {
            m_SampleGroup = new Group("TDL CaT", 1);
            m_sampleHostNation = new Nation("United Kingdom", 1) { Abbreviation = "GBR", ShortAbbreviation = "GB" };
            MockRepositoryFacade = UnitOfWorkMocker.MockUnitOfWork();
            PrepareMeetingRepository();
            MockRepositoryFacade.RegisterMockRepository(UnitOfWorkMocker.MockNationSetup().Object);
            MockRepositoryFacade.RegisterMockRepository(UnitOfWorkMocker.MockGroupSetup().Object);

            // Create a releasability model to use in meeting view models.
            _releasabilityEditorModel = ReleasabilityEditorModelBuilderMocker
                .GetMockedBuilder()
                .SetEditorUser(UserModels.GetValidUser())
                .SetSelectedReleasability(ReleasabilityModels.GetValidReleasability())
                .Build();
            _classificationEditorModelBuilder = ClassificationEditorModelBuilderMocker.GetMockedBuilder();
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
                End = DateTime.Parse("17/10/2014"),
                Releasability = _releasabilityEditorModel,
                Classification = new ClassificationEditorModel(1)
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
            groupRepo.Setup(gr => gr.Get(It.IsAny<int>())).Returns(new Group("Test", 1));
            MockRepositoryFacade.RegisterMockRepository(groupRepo.Object);
            var controller = new MeetingController(
                MockObject.Get<ILogger>(),
                MockRepositoryFacade.Object,
                ReleasabilityEditorModelBuilderMocker.GetMockedBuilder(),
                MockObject.Get<IMeetingService>(),
                MockObject.Get<IClassificationService>(),
                MockObject.Get<IReleasabilityService>(),
                _classificationEditorModelBuilder);
            var view = controller.Index(1) as ViewResult;

            Assert.IsNotNull(view);
            var model = view.Model as MeetingSimpleListViewModel;

            Assert.IsNotNull(model);
            Assert.IsTrue(model.Meetings.Any());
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
                ReleasabilityEditorModelBuilderMocker.GetMockedBuilder(),
                MockObject.Get<IMeetingService>(),
                MockObject.Get<IClassificationService>(),
                MockObject.Get<IReleasabilityService>(),
                _classificationEditorModelBuilder);
            var httpStatusErrorResult = controller.Update(1) as HttpStatusCodeResult;

            Assert.IsNotNull(httpStatusErrorResult);
            Assert.AreEqual(HttpStatusCode.NotFound, (HttpStatusCode)httpStatusErrorResult.StatusCode);
        }

        /// <summary>
        /// Ensure that action to update a meeting with a view model result in a call to the repository and that the view is redirected
        /// </summary>
        [TestMethod]
        public void UpdateMeeting_Test()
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
                Id = 1,
                Releasability = _releasabilityEditorModel,
                Classification = new ClassificationEditorModel(1)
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
                Id = 1,
                Classification = new ClassificationEditorModel(1)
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
                Id = 1,
                Classification = new ClassificationEditorModel(1)
            };

            var mockMeetingRepo = new Mock<GenericRepository<Meeting>>();

            var controller = MeetingControllerFactory(mockMeetingRepo);

            var actionResult = controller.Update(viewModel);

            Assert.IsNotNull(actionResult);
        }

        /// <summary>
        /// Mocks various parts of the system used by the tests below.
        /// </summary>
        /// <param name="mockMeetingRepo"></param>
        /// <returns></returns>
        private MeetingController MeetingControllerFactory(Mock<GenericRepository<Meeting>> mockMeetingRepo)
        {
            var meetingToUpdate = new Meeting(
                1,
                DateTime.Parse("17/10/2011"),
                DateTime.Parse("20/10/2011"),
                m_SampleGroup,
                1)
            {
                Classification = ClassificationModels.GetValidClassification(),
                Status = Domain.Models.Enums.MeetingStatus.Open,
                Releasability = ReleasabilityModels.GetValidReleasability()
            };

            var originatorsChoice = new Releasability("Originators Choice", 1);

            var mockReleasability = new Mock<GenericRepository<Releasability>>();
            mockReleasability.Setup(
                s => s.Get(It.IsAny<Expression<Func<Releasability, bool>>>(), It.IsAny<bool>(), It.IsAny<bool>()))
                .Returns(new List<Releasability>() { originatorsChoice });

            mockMeetingRepo.Setup(r => r.Get(It.IsAny<int>()))
                .Returns(meetingToUpdate);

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
                .Returns(new Group("some cap team group"));

            MockRepositoryFacade.RegisterMockRepository(mockGroup.Object);
            MockRepositoryFacade.RegisterMockRepository(mockMeetingRepo.Object);
            MockRepositoryFacade.RegisterMockRepository(mockReleasability.Object);
            MockRepositoryFacade.RegisterMockRepository(mockVotingPeriod.Object);
            MockRepositoryFacade.RegisterMockRepository(mockCommunityRepository.Object);
            MockRepositoryFacade.RegisterMockRepository(UnitOfWorkMocker.MockUserSetup().Object);
            MockRepositoryFacade.RegisterMockRepository(UnitOfWorkMocker.MockReleasabilitySetup().Object);
            var meetingController = new MeetingController(
                MockObject.Get<ILogger>(),
                MockRepositoryFacade.Object,
                ReleasabilityEditorModelBuilderMocker.GetMockedBuilder(),
                MockObject.Get<IMeetingService>(),
                MockObject.Get<IClassificationService>(),
                MockObject.Get<IReleasabilityService>(),
                _classificationEditorModelBuilder);

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref meetingController);

            return meetingController;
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
    }
}
