using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Controllers;
using System.Web.Mvc;

using Moq;
using Nato.Cms.Models.Domain;
using Nato.Cms.App.Web.Models;
using System.Linq;
using Nato.Cms.Data;
using System.Net;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;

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


        [TestInitialize]
        public void InitaliseTests()
        {
            m_SampleGroup = new Group(1, "TDL CaT");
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

            var controller = new MeetingController(MockObject.Get<ILogger>(), MockRepositoryFacade.Object, MockObject.Get<IMembershipService>(), MockObject.Get<IProfileService>());
            var view = controller.New(m_SampleGroup.Id) as ViewResult;
            Assert.IsNotNull(view);
            Assert.AreEqual("New", view.ViewName);

            var viewModel = view.Model as MeetingViewModel;

            Assert.IsNotNull(viewModel);

            var isModelEmpty = viewModel.HostId == null && viewModel.Id == default(int);

            Assert.IsTrue(isModelEmpty);
            Assert.AreEqual(viewModel.GroupId, m_SampleGroup.Id);
            Assert.AreEqual(8, viewModel.Number);
        }

        /// <summary>
        /// Ensure that the new meeting view model is saved to the repository 
        /// </summary>
        [TestMethod]
        public void NewActionModelSupplied_Test()
        {

            var viewModel = new MeetingViewModel() { GroupId = m_SampleGroup.Id, Start = DateTime.Parse("13/10/2014"), End = DateTime.Parse("17/10/2014") };
            var controller = new MeetingController(MockObject.Get<ILogger>(), MockRepositoryFacade.Object, MockObject.Get<IMembershipService>(), MockObject.Get<IProfileService>());

            var returnedAction = controller.New(viewModel);

            Assert.AreEqual(1, m_SampleMeetingRepositorySaveCallCount);
            Assert.IsNotNull(returnedAction as RedirectToRouteResult);
        }

        /// <summary>
        /// Ensure that when a poor view model is passed to the controller it fails validation
        /// </summary>
        [TestMethod]
        public void NewActionFailValidation_Test()
        {
            var viewModel = new MeetingViewModel();
            var controller = new MeetingController(MockObject.Get<ILogger>(), MockRepositoryFacade.Object, MockObject.Get<IMembershipService>(), MockObject.Get<IProfileService>());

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
            var controller = new MeetingController(MockObject.Get<ILogger>(), MockRepositoryFacade.Object, MockObject.Get<IMembershipService>(), MockObject.Get<IProfileService>());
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
            var controller = new MeetingController(MockObject.Get<ILogger>(), MockRepositoryFacade.Object, MockObject.Get<IMembershipService>(), MockObject.Get<IProfileService>());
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

            var meetingToUpdate = new Meeting(1, DateTime.Parse("17/10/2011"), DateTime.Parse("20/10/2011"), m_SampleGroup);

            mockMeetingRepo.Setup(r => r.Get(meetingToUpdate.Id))
                .Returns(meetingToUpdate);
            MockRepositoryFacade.RegisterMockRepository(mockMeetingRepo.Object);
            var viewModel = new MeetingViewModel() { HostId = m_sampleHostNation.Id, GroupId = m_SampleGroup.Id, Start = DateTime.Parse("17/10/2011"), End = DateTime.Parse("20/10/2011"), Location = "Spain" };

            var controller = new MeetingController(MockObject.Get<ILogger>(), MockRepositoryFacade.Object, MockObject.Get<IMembershipService>(), MockObject.Get<IProfileService>());
            var result = controller.Update(viewModel) as RedirectToRouteResult;

            Assert.AreEqual(saveCallCount, 1);
            Assert.IsNotNull(result);

        }

        /// <summary>
        /// Ensures that the controller handles models that fail validation correctly
        /// </summary>
        [TestMethod]
        public void UpdateMeetingModelFailsValidation_Test()
        {


            var viewModel = new MeetingViewModel();
            var controller = new MeetingController(MockObject.Get<ILogger>(), MockRepositoryFacade.Object, MockObject.Get<IMembershipService>(), MockObject.Get<IProfileService>());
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
            var mockMeetingRepo = new Mock<GenericRepository<Meeting>>();

            var meetingToUpdate = new Meeting(1, DateTime.Parse("17/10/2011"), DateTime.Parse("20/10/2011"), m_SampleGroup);


            mockMeetingRepo.Setup(r => r.Get(meetingToUpdate.Id))
                .Returns(meetingToUpdate);

            mockMeetingRepo.Setup(r => r.Save(It.IsAny<Meeting>()))
                .Throws<Exception>();

            MockRepositoryFacade.RegisterMockRepository(mockMeetingRepo.Object);
            var viewModel = new MeetingViewModel { HostId = m_sampleHostNation.Id, GroupId = m_SampleGroup.Id, Start = DateTime.Parse("17/10/2011"), End = DateTime.Parse("20/10/2011"), Location = "Spain" };
            var controller = new MeetingController(MockObject.Get<ILogger>(), MockRepositoryFacade.Object, MockObject.Get<IMembershipService>(), MockObject.Get<IProfileService>());

            var actionResult = controller.Update(viewModel) as ViewResult;

            Assert.IsNotNull(actionResult);
            Assert.AreEqual(actionResult.Model, viewModel);


        }

    }
}