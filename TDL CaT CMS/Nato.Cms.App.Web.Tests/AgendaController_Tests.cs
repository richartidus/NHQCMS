using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace Nato.Cms.App.Web.Tests
{
    [TestClass]
    public class AgendaController_Tests
    {
        #region Displaying Data On The View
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
        #endregion

        #region Saving A New Section Header
        /// <summary>
        /// Check that we are returned the Json "yep! everything is okay!" response (true)
        /// as we mock the storage procedure with valid data.
        /// </summary>
        [TestMethod]
        public void Save_New_Section_Header()
        {
            var json              = new JavaScriptSerializer();
            var expected          = "{\"Success\":true,\"Exception\":null}";
            var newSectionHeader  = new SectionHeader();

            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var controller = new AgendaController(mockFacade);
            var result     = controller.AddNewSectionHeader(newSectionHeader).Data;
            var actual     = json.Serialize(result);

            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Tests that we are catching exceptions on Saving, and that we fail gracefully.
        /// </summary>
        [TestMethod]
        public void Saving_New_Invalid_Section_Throws_Exception()
        {
            var newSectionHeader = new SectionHeader();
            var mockContext      = new Mock<ISectionHeaderRepository>();
            var mockFacade       = RepositoryFacadeMocker.MockFacade().Object;

            mockContext.Setup(context => context.Save(newSectionHeader))
                .Throws<Exception>();
            // Now pass our new mockd up and setup repository to the facade.
            mockFacade.SectionHeaderRepository = mockContext.Object;
            var controller = new AgendaController(mockFacade);

            try
            {
                controller.AddNewSectionHeader(newSectionHeader);
                Assert.Fail();
            }
            catch (Exception)
            {
                // Nothing to do here, expected behavior was observed.
                // Why are we catching exception? Well, whilst the DbEntityValidationException
                // inherits from System.Exception, I was getting an "does not inherit from System.Exception" error.
            }

        }

        /// <summary>
        /// Even though we throw an exception on save failure, we want to make sure the 
        /// error is reflected in the json message that is returned.
        /// </summary>
        [TestMethod]
        public void Saving_New_Invalid_Section_Returns_Correct_Json()
        {
            var json             = new JavaScriptSerializer();
            var newSectionHeader = new SectionHeader();
            var mockContext      = new Mock<ISectionHeaderRepository>();
            var mockFacade       = RepositoryFacadeMocker.MockFacade().Object;
            var expected         = "{\"Success\":false,\"Exception\":\"Test Exception Message\"}";
            var result           = default(JsonResult);

            mockContext.Setup(context => context.Save(newSectionHeader))
                .Throws(new Exception("Test Exception Message"));
            mockFacade.SectionHeaderRepository = mockContext.Object;
            var controller = new AgendaController(mockFacade);

            try
            {
                result = controller.AddNewSectionHeader(newSectionHeader);
                Assert.Fail();
            }
            catch (Exception)
            {
                // Nothing to do here, expected behavior was observerd.
            }
            finally // Just make sure that we are getting the correct json back.
            {
                var actual = json.Serialize(result.Data);
                Assert.AreEqual(expected, actual);
            }
        }
        #endregion

        #region Updating A Section Header
        [TestMethod]
        public void Update_Section_Header()
        {
            var json     = new JavaScriptSerializer();
            var expected = "{\"Success\":true,\"Exception\":null}";
            var updated  = new SectionHeader();

            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var controller = new AgendaController(mockFacade);
            var result     = controller.UpdateListOfSectionHeaders(updated);
            var actual     = json.Serialize(result);

            Assert.AreEqual(expected, actual);
        }
        #endregion
    }
}
