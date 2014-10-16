using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nato.Cms.App.Web.Controllers;
using System.Web.Mvc;
using Nato.Cms.Data.Repositories;
using Moq;
using Nato.Cms.Models.Domain;
using Nato.Cms.App.Web.Models;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Data;
using System.Net;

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
        /// Sample group repository test can utilise
        /// </summary>
        private IGroupRepository m_SampleGroupRepository { get; set; }

        /// <summary>
        /// SAmple nation repository for use in unit tests
        /// </summary>
        private INationRepository m_SampleNationRepository { get; set; }

        /// <summary>
        /// Number of times the sample meetings save method was called during the test
        /// </summary>
        private int m_SampleMeetingRepositorySaveCallCount { get; set; }

        /// <summary>
        /// Sample meeting repository for use in tests
        /// </summary>
        private IMeetingRepository m_sampleMeetingRepository { get; set; }
    

        [TestInitialize]
        public void InitaliseTests()
        {
            m_SampleGroup = new Group(1, "TDL CaT");
            m_sampleHostNation = new Nation("United Kingdom", 1) { Abbreviation = "GBR", ShortAbbreviation = "GB" };
            
            PrepareGroupRepository();
            PrepareNationRepository();
            PrepareMeetingRepository();
        }

        /// <summary>
        /// Prepares the sample meeting repository 
        /// </summary>
        private void PrepareMeetingRepository()
        {
            m_SampleMeetingRepositorySaveCallCount = 0;

            var meetings = new List<Meeting>()
            {
                new Meeting(1, DateTime.Parse("17/10/2011"), DateTime.Parse("20/10/2011"), m_SampleGroup, 1)
                {
                    Host = m_sampleHostNation
                },
                new Meeting(2, DateTime.Parse("06/02/2012"), DateTime.Parse("09/02/2012"), m_SampleGroup, 2)
                {
                    Host = m_sampleHostNation
                },
                new Meeting(3, DateTime.Parse("11/06/2012"), DateTime.Parse("15/06/2012"), m_SampleGroup, 3)
                {
                    Host = m_sampleHostNation
                },
                new Meeting(4, DateTime.Parse("05/11/2012"), DateTime.Parse("09/11/2012"), m_SampleGroup, 4)
                {
                    Host = m_sampleHostNation
                },
                new Meeting(5, DateTime.Parse("18/02/2013"), DateTime.Parse("21/02/2013"), m_SampleGroup, 5)
                {
                    Host = m_sampleHostNation
                },
                new Meeting(6, DateTime.Parse("03/06/2013"), DateTime.Parse("07/06/2013"), m_SampleGroup, 6)
                {
                    Host = m_sampleHostNation
                },
                new Meeting(7, DateTime.Parse("28/10/2013"), DateTime.Parse("31/10/2013"), m_SampleGroup, 7)
                {
                    Host = m_sampleHostNation
                },
            };

            var mockMeeting = new Mock<IMeetingRepository>();
            mockMeeting.Setup(r => r.Save(It.IsAny<Meeting>()))
                .Callback<Meeting>(m=>m_SampleMeetingRepositorySaveCallCount++);
            mockMeeting.Setup(r => r.Get())
                .Returns(
                   meetings
                );

            mockMeeting.Setup(r => r.Get(m_SampleGroup))
                .Returns(meetings);

            m_sampleMeetingRepository = mockMeeting.Object;

        }

        /// <summary>
        /// Prepares the sample group repository for use in tests
        /// </summary>
        private void PrepareNationRepository()
        {
            var nationRepository = new Mock<INationRepository>();
            nationRepository.Setup(r => r.Get())
                .Returns
                (
                    new List<Nation>()
                );

            nationRepository.Setup(repo => repo.Get(1))
                .Returns(m_sampleHostNation);

            m_SampleNationRepository = nationRepository.Object;
        }

        /// <summary>
        /// Prepares group repository for use in test
        /// </summary>
        private void PrepareGroupRepository()
        {
            var groupRepository = new Mock<IGroupRepository>();
         
            groupRepository.Setup(r => r.Get(m_SampleGroup.Id))
                .Returns
                (
                    m_SampleGroup
                );

            m_SampleGroupRepository = groupRepository.Object;
        }

        /// <summary>
        /// Ensure calling New action of controller returns the New view
        /// </summary>
        [TestMethod]
        public void NewActionReturnsNewViewWithAppropriateModel_Test()
        {

            var controller = new MeetingController(m_sampleMeetingRepository, m_SampleNationRepository, m_SampleGroupRepository);
            var view = controller.New(m_SampleGroup.Id) as ViewResult;
            Assert.AreEqual("New", view.ViewName);

            var viewModel = view.Model as MeetingViewModel;

            var isModelEmpty = viewModel.HostId == default(int) && viewModel.Id == default (int);

            Assert.IsTrue(isModelEmpty);
            Assert.AreEqual(viewModel.GroupId, m_SampleGroup.Id);
            Assert.AreEqual(8,viewModel.Number);
        }

        /// <summary>
        /// Ensure that the new meeting view model is saved to the repository 
        /// </summary>
        [TestMethod]
        public void NewActionModelSupplied_Test()
        {

           

            var viewModel = new MeetingViewModel() { GroupId = m_SampleGroup.Id, Start = DateTime.Parse("13/10/2014"), End = DateTime.Parse("17/10/2014") };
            var controller = new MeetingController(m_sampleMeetingRepository, m_SampleNationRepository, m_SampleGroupRepository);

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
            var viewModel = new MeetingViewModel() { };
            var controller = new MeetingController(m_sampleMeetingRepository, m_SampleNationRepository, null);
            
            controller.ModelState.AddModelError("test", "test");
            var actionResult = controller.New(viewModel) as ViewResult;

            Assert.AreEqual(actionResult.Model, viewModel);
            Assert.AreEqual(0, m_SampleMeetingRepositorySaveCallCount);

        }

        /// <summary>
        /// Ensure that index action returns a view with appropriate data
        /// </summary>
        [TestMethod]
        public void IndexAction_Test()
        {
            var controller = new MeetingController(m_sampleMeetingRepository, m_SampleNationRepository, m_SampleGroupRepository);
            var view = controller.Index(1) as ViewResult;
            var model = view.Model as MeetingIndexViewModel;

            Assert.AreEqual(7, model.Meetings.Count());
        }

        /// <summary>
        /// Test to ensure if a meeting does not exist that update action returns bad request status code
        /// </summary>
        [TestMethod]
        public void UpdatingMeetingNotExistRequest()
        {
            var mockMeetingRepo = new Mock<IMeetingRepository>();
            mockMeetingRepo.Setup(repo => repo.Get(It.IsAny<int>())).Throws<EntityNotFoundException>();
            var controller = new MeetingController(mockMeetingRepo.Object, null, null);
            var httpStatusErrorResult = controller.Update(1) as HttpStatusCodeResult;
            Assert.AreEqual(HttpStatusCode.NotFound, (HttpStatusCode)httpStatusErrorResult.StatusCode);
        }

        /// <summary>
        /// Ensure that action to update a meeting with a view model result in a call to the repository and that the view is redirected
        /// </summary>
        [TestMethod]
        public void UpdateNation_Test()
        {
            var mockMeetingRepo = new Mock<IMeetingRepository>();
            var saveCallCount = 0;
            mockMeetingRepo.Setup(r => r.Save(It.IsAny<Meeting>()))
                .Callback<Meeting>(n => saveCallCount++);

            var meetingToUpdate = new Meeting(1, DateTime.Parse("17/10/2011"), DateTime.Parse("20/10/2011"), m_SampleGroup);

            mockMeetingRepo.Setup(r => r.Get(meetingToUpdate.Id))
                .Returns(meetingToUpdate);

            var viewModel = new MeetingViewModel() { HostId = m_sampleHostNation.Id, GroupId = m_SampleGroup.Id, Start = DateTime.Parse("17/10/2011"), End = DateTime.Parse("20/10/2011"), Location = "Spain" };

            var controller = new MeetingController(mockMeetingRepo.Object, m_SampleNationRepository,m_SampleGroupRepository);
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
            var controller = new MeetingController(m_sampleMeetingRepository, m_SampleNationRepository, null);
            controller.ModelState.AddModelError("test", "test");

            var actionResult = controller.Update(viewModel) as ViewResult;

            Assert.AreEqual(0, m_SampleMeetingRepositorySaveCallCount);
            Assert.AreEqual(actionResult.Model, viewModel);

        }

        /// <summary>
        /// Ensure that  the controller handles an unexcepted exception gracefully
        /// </summary>
        [TestMethod]
        public void UpdateMeetingExceptionThrown_Test()
        {
            var mockMeetingRepo = new Mock<IMeetingRepository>();

            var meetingToUpdate = new Meeting(1, DateTime.Parse("17/10/2011"), DateTime.Parse("20/10/2011"), m_SampleGroup);


            mockMeetingRepo.Setup(r => r.Get(meetingToUpdate.Id))
                .Returns(meetingToUpdate);

            mockMeetingRepo.Setup(r => r.Save(It.IsAny<Meeting>()))
                .Throws<Exception>();


            var viewModel = new MeetingViewModel { HostId = m_sampleHostNation.Id, GroupId = m_SampleGroup.Id, Start = DateTime.Parse("17/10/2011"), End = DateTime.Parse("20/10/2011"), Location = "Spain" };
            var controller = new MeetingController(mockMeetingRepo.Object, m_SampleNationRepository, null);

            var actionResult = controller.Update(viewModel) as ViewResult;

            Assert.AreEqual(actionResult.Model, viewModel);


        }

    }
}