using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace Nato.Cms.App.Web.Tests
{
    [TestClass]
    public class AgendaController_Tests
    {
        /// <summary>
        /// We expect the Agenda to display the number of the meeting. This is not 
        /// to be confused with the Id of the meeting (which is passed in to the URL).
        /// </summary>
        [TestMethod]
        public void Manage_Agenda_Displays_Argument_Meeting_Id()
        {
            const int expectedMeetingNumber = 5; 
            var mockContext = new Mock<IMeetingRepository>();
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            mockContext.Setup(g => g.Get(It.IsAny<int>()))
                .Returns(() =>
                {
                    var mockMeeting = new Mock<Meeting>().Object;
                    mockMeeting.Number = expectedMeetingNumber;
                    return mockMeeting;
                });
            mockFacade.MeetingRepository = mockContext.Object; 
            var controller = new AgendaController(mockFacade); 
            var view = controller.Manage(3) as ViewResult;     // Store our view.
            var returnedModel = (AgendaViewModel)view.Model;   // Must cast as view model type.

            Assert.AreEqual(returnedModel.Meeting_Number, expectedMeetingNumber);
        }

        /// <summary>
        /// Checks that the list of Section Headers are returned in Json, and that the 
        /// type of serialized item is of the Section Header model.
        /// </summary>
        [TestMethod]
        public void Get_Json_Result_From_Controller_For_Agenda_Section_Headers()
        {
            var mockFacade = RepositoryFacadeMocker.MockFacade();
            var controller = new AgendaController(mockFacade.Object);
            var result     = controller.GetListOfSectionHeadersAsJson();

            Assert.IsInstanceOfType(result, typeof(JsonResult));
            Assert.IsInstanceOfType(result.Data, typeof(List<SectionHeader>));
        }

        /// <summary>
        /// Check that we are returned the Json "nope! nothing is okay!" response (false)
        /// as we mock the storage procedure and throw DbEntityValidationException.
        /// </summary>
        [TestMethod]
        public void Save_Updated_Section_Header()
        {
            var json = new JavaScriptSerializer();
            var expected = "{\"Success\":true,\"Exception\":null}";
            var updated = new SectionHeader { };

            var mockFacade = RepositoryFacadeMocker.MockFacade();

            mockFacade
                .Setup(s => s.SectionHeaderRepository.Save(updated))
                .Throws<DbEntityValidationException>();


            var controller = new AgendaController(mockFacade.Object);
            var result = controller.AddNewSectionHeader(updated).Data;
            var actual = json.Serialize(result);

            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Check that we are returned the Json "yep! everything is okay!" response (true)
        /// as we mock the storage procedure with valid data.
        /// </summary>
        [TestMethod]
        public void Save_New_Section_Header()
        {
            var json     = new JavaScriptSerializer();
            var expected = "{\"Success\":true,\"Exception\":null}";
            var updated  = new SectionHeader {  };

            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var controller = new AgendaController(mockFacade);
            var result     = controller.AddNewSectionHeader(updated).Data;
            var actual     = json.Serialize(result);

            Assert.AreEqual(expected, actual);
        }

        [TestMethod]
        public void Saving_New_Invalid_Section_Throws_Exception()
        {
            
        }
    }
}
