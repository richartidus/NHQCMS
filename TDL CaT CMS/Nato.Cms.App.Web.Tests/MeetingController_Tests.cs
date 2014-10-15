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
        /// Ensure calling New action of controller returns the New view
        /// </summary>
        [TestMethod]
        public void NewActionReturnsNewViewWithAppropriateModel_Test()
        {

            var tdlCatGroup = new Group(1,"TDL CaT");
            var groupRepository = new Mock<IGroupRepository>();

            groupRepository.Setup(r => r.Get(tdlCatGroup.Id))
                .Returns
                (
                   tdlCatGroup
                );

            var meetingRepository = new Mock<IMeetingRepository>();

            meetingRepository.Setup(r => r.Get(tdlCatGroup))
                .Returns
                (
                    new List<Meeting>()
                    {
                        new Meeting(1,DateTime.Parse("14/07/2014"),DateTime.Parse("18/07/2014"),tdlCatGroup),
                        new Meeting(2,DateTime.Parse("13/10/2014"),DateTime.Parse("17/10/2014"),tdlCatGroup)
                    }
                );

            var nationRepository = new Mock<INationRepository>();
            nationRepository.Setup(r => r.Get())
                .Returns
                (
                    new List<Nation>()
                );



            var controller = new MeetingController(meetingRepository.Object, nationRepository.Object, groupRepository.Object);           
            var view = controller.New(tdlCatGroup.Id) as ViewResult;
            Assert.AreEqual("New",view.ViewName);

            var viewModel = view.Model as MeetingViewModel;
            Assert.AreEqual(viewModel.GroupId, tdlCatGroup.Id);
            Assert.AreEqual(viewModel.Number, 3);
        }

      

        /// <summary>
        /// Ensure that the new meeting view model is saved to the repository 
        /// </summary>
        [TestMethod]
        public void NewActionModelSupplied_Test()
        {

            int callCount = 0;            
            var mockMeetingRepo = new Mock<IMeetingRepository>();

            var tdlCatGroup = new Group(1,"TDL CaT"){};
            var hostNation = new Nation("United Kingdom",1) { Abbreviation = "GBR", ShortAbbreviation = "GB" };

            mockMeetingRepo.Setup(repo =>repo.Save(It.IsAny<Meeting>())).Callback<Meeting>
                (n=> callCount++);

              var mockGroupRepo = new Mock<IGroupRepository>();
              mockGroupRepo.Setup(r => r.Get(1))
                  .Returns(tdlCatGroup);

              var nationRepo = new Mock<INationRepository>();

              nationRepo.Setup(repo => repo.Get(1))
                  .Returns(hostNation);

            var viewModel = new MeetingViewModel() { GroupId = tdlCatGroup.Id,Start = DateTime.Parse("13/10/2014"), End =DateTime.Parse("17/10/2014") };
            var controller = new MeetingController(mockMeetingRepo.Object, nationRepo.Object, mockGroupRepo.Object);

            var returnedAction = controller.New(viewModel);

            Assert.AreEqual(1, callCount);
            Assert.IsNotNull(returnedAction as RedirectToRouteResult);
        }

        /// <summary>
        /// Ensure that when a poor view model is passed to the controller it fails validation
        /// </summary>
        [TestMethod]
        public void NewActionFailValidation_Test()
        {

            var saveCallCount = 0;
            var mockMeetingRepository = new Mock<IMeetingRepository>();
            
            mockMeetingRepository.Setup(r => r.Save(It.IsAny<Meeting>()))
                .Callback<Meeting>(n => saveCallCount++);

            var mockNationRepository = new Mock<INationRepository>();
            mockNationRepository.Setup(repo => repo.Get())
                .Returns(new List<Nation>());


          
            var viewModel = new MeetingViewModel() { };
            var controller = new MeetingController(mockMeetingRepository.Object, mockNationRepository.Object, null);
            controller.ModelState.AddModelError("test", "test");
            var actionResult = controller.New(viewModel) as ViewResult;

            Assert.AreEqual(actionResult.Model,viewModel);
            Assert.AreEqual(0, saveCallCount);


        }

        /// <summary>
        /// Ensure that index action returns a view with appropriate data
        /// </summary>
        [TestMethod]
        public void IndexAction_Test()
        {
            var mockMeetingRepo = new Mock<IMeetingRepository>();
            var tdlCatGroup = new Group(1, "TDL CaT");
            var hostNation = new Nation("Belgium", 1) { Abbreviation = "BEL", ShortAbbreviation = "BE" };

            mockMeetingRepo.Setup(m => m.Get(tdlCatGroup)).Returns
                (
                    new List<Meeting>()
                    {
                        new Meeting(1,DateTime.Parse("17/10/2011"),DateTime.Parse("20/10/2011"),tdlCatGroup,1){Host=hostNation},
                        new Meeting(2,DateTime.Parse("06/02/2012"),DateTime.Parse("09/02/2012"),tdlCatGroup,2){Host=hostNation},
                        new Meeting(3,DateTime.Parse("11/06/2012"),DateTime.Parse("15/06/2012"),tdlCatGroup,3){Host=hostNation},
                        new Meeting(4,DateTime.Parse("05/11/2012"),DateTime.Parse("09/11/2012"),tdlCatGroup,4){Host=hostNation},
                        new Meeting(5,DateTime.Parse("18/02/2013"),DateTime.Parse("21/02/2013"),tdlCatGroup,5){Host=hostNation},
                        new Meeting(6,DateTime.Parse("03/06/2013"),DateTime.Parse("07/06/2013"),tdlCatGroup,6){Host=hostNation},
                        new Meeting(7,DateTime.Parse("28/10/2013"),DateTime.Parse("31/10/2013"),tdlCatGroup,7){Host=hostNation},
                    }
                );

            var mockNationRepo = new Mock<INationRepository>();
            mockNationRepo.Setup(r => r.Get())
                .Returns(new List<Nation>());

            var mockGroupRepository = new Mock<IGroupRepository>();

            

            mockGroupRepository.Setup(r => r.Get(1))
                .Returns(tdlCatGroup);


            var controller = new MeetingController(mockMeetingRepo.Object,mockNationRepo.Object,mockGroupRepository.Object);
            var view = controller.Index(1) as ViewResult;
            var model = view.Model as MeetingIndexViewModel;
            
            Assert.AreEqual(7,model.Meetings.Count());
        }

        /// <summary>
        /// Test to ensure if a meeting does not exist that update action returns bad request status code
        /// </summary>
        [TestMethod]
        public void UpdatingMeetingNotExistRequest()
        {

            var mockMeetingRepo = new Mock<IMeetingRepository>();
            mockMeetingRepo.Setup(repo => repo.Get(It.IsAny<int>())).Throws<EntityNotFoundException>();         
            var controller = new MeetingController(mockMeetingRepo.Object,null,null);
            var httpStatusErrorResult = controller.Update(1) as HttpStatusCodeResult;
            Assert.AreEqual(HttpStatusCode.BadRequest, (HttpStatusCode)httpStatusErrorResult.StatusCode);
        }

        /// <summary>
        /// Ensure that action to update a meeting with a view model result in a call to the repository and that the view is redirected
        /// </summary>
        [TestMethod]
        public void UpdateNation_Test()
        {
            var group = new Group(1, "TDL CaT");


            var mockMeetingRepo = new Mock<IMeetingRepository>();
            var saveCallCount = 0;
            mockMeetingRepo.Setup(r => r.Save(It.IsAny<Meeting>()))
                .Callback<Meeting>(n => saveCallCount++);

            var meetingToUpdate = new Meeting(1, DateTime.Parse("17/10/2011"), DateTime.Parse("20/10/2011"), group);

            var host = new Nation("Belgium",1);

            var mockNationRepo = new Mock<INationRepository>();
            mockNationRepo.Setup(r => r.Get(host.Id)).Returns(host);

            

            mockMeetingRepo.Setup(r => r.Get(meetingToUpdate.Id))
                .Returns(meetingToUpdate);

            var mockGroupRepository = new Mock<IGroupRepository>();
            mockGroupRepository.Setup(r => r.Get(group.Id))
                .Returns(group);

            var viewModel = new MeetingViewModel() { HostId = host.Id, GroupId = group.Id,Start= DateTime.Parse("17/10/2011"), End=DateTime.Parse("20/10/2011"), Location="Spain"};

            var controller = new MeetingController(mockMeetingRepo.Object,mockNationRepo.Object,mockGroupRepository.Object);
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
             var mockMeetingRepo = new Mock<IMeetingRepository>();
            var saveCallCount = 0;
            
            
            mockMeetingRepo.Setup(r => r.Save(It.IsAny<Meeting>()))
                .Callback<Meeting>(n => saveCallCount++);

            var mockNationRepo = new Mock<INationRepository>();
            mockNationRepo.Setup(r => r.Get())
                .Returns(new List<Nation>());
            
            var viewModel = new MeetingViewModel();
            var controller = new MeetingController(mockMeetingRepo.Object,mockNationRepo.Object,null);
            controller.ModelState.AddModelError("test", "test");

            var actionResult = controller.Update(viewModel) as ViewResult;

            Assert.AreEqual(0, saveCallCount);
            Assert.AreEqual(actionResult.Model, viewModel);

        }

        /// <summary>
        /// Ensure that  the controller handles an unexcepted exception gracefully
        /// </summary>
        [TestMethod]
        public void UpdateMeetingExceptionThrown_Test()
        {
            var mockMeetingRepo = new Mock<IMeetingRepository>();

            var group = new Group(1, "TDL CaT");

            var meetingToUpdate = new Meeting(1, DateTime.Parse("17/10/2011"), DateTime.Parse("20/10/2011"), group);

            var host = new Nation("Belgium", 1);

            var mockNationRepo = new Mock<INationRepository>();
            mockNationRepo.Setup(r => r.Get(host.Id)).Returns(host);



            mockMeetingRepo.Setup(r => r.Get(meetingToUpdate.Id))
                .Returns(meetingToUpdate);

            var mockGroupRepository = new Mock<IGroupRepository>();
            mockGroupRepository.Setup(r => r.Get(group.Id))
                .Returns(group);

            mockMeetingRepo.Setup(r => r.Save(It.IsAny<Meeting>()))
                .Throws<Exception>();

            mockNationRepo.Setup(r => r.Get())
            .Returns(new List<Nation>());


            var viewModel = new MeetingViewModel{ HostId = host.Id, GroupId = group.Id, Start = DateTime.Parse("17/10/2011"), End = DateTime.Parse("20/10/2011"), Location = "Spain" };
            var controller = new MeetingController(mockMeetingRepo.Object,mockNationRepo.Object,null);

            var actionResult = controller.Update(viewModel)as ViewResult;

            Assert.AreEqual(actionResult.Model, viewModel);


        }
    
    }
}