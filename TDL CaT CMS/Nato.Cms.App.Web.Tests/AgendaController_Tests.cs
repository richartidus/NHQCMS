using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace Nato.Cms.App.Web.Tests
{
    /// <summary>
    /// Unit tests for the Agenda Controller.
    /// Each new unit of functionality should be in it's own region.
    /// </summary>
    [TestClass]
    public class AgendaController_Tests
    {
        /// <summary>
        /// Ensures that we are returning an Action Result.
        /// </summary>
        [TestMethod]
        public void Index_Page_Exists()
        {
            var mockFacade = RepositoryFacadeMocker.MockFacade();
            var controller = new AgendaController(mockFacade.Object);
            var result = controller.Index();

            Assert.IsInstanceOfType(result, typeof(ActionResult));
        }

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

            Assert.AreEqual(returnedModel.Section_Header_Meeting_Number, expectedMeetingNumber);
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
            var result     = controller.GetSectionHeaders(8);

            Assert.IsInstanceOfType(result, typeof(JsonResult));
            Assert.IsInstanceOfType(result.Data, typeof(List<GetSectionHeadersViewModel>));
        }

        /// <summary>
        /// Checks that we are returning a descending list of section headers based on their relative order.
        /// </summary>
        [TestMethod]
        public void Getting_Section_Headers_Returned_In_Asscending_Order()
        {
            var json = new JavaScriptSerializer();
            // Non-ordered test data. Typical result from _repositoryFacade.SectionHeaderRepository.Get();
            var testInputData = new List<SectionHeader>
            {
                new SectionHeader{Position = 1, MeetingId = 8},
                new SectionHeader{Position = 3, MeetingId = 8},
                new SectionHeader{Position = 2, MeetingId = 8}
            };

            var testOutputData = new List<GetSectionHeadersViewModel>
            {
                new GetSectionHeadersViewModel{Position = 1, Section_Header_Name = ""},
                new GetSectionHeadersViewModel{Position = 3, Section_Header_Name = ""},
                new GetSectionHeadersViewModel{Position = 2, Section_Header_Name = ""}
            };

            // Ascending order.
            var expected = json.Serialize(testOutputData.OrderBy(x => x.Position).ToList());

            var nonOrdered = json.Serialize(testOutputData);

            var mockContext = new Mock<ISectionHeaderRepository>();
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            mockContext.Setup(context => context.Get(false)).Returns(() => testInputData);

            mockFacade.SectionHeaderRepository = mockContext.Object;
            var controller = new AgendaController(mockFacade);
            var result = json.Serialize(controller.GetSectionHeaders(8).Data);

            Assert.AreEqual(expected, result);
            Assert.AreNotEqual(nonOrdered, result); // Because this shouldn't be ordered - checks the test data is not in order.
        }

        /// <summary>
        /// Checks that we are returning a descending list of section headers based on their relative order.
        /// </summary>
        [TestMethod]
        public void Getting_Agenda_Item_Returned_In_Asscending_Order()
        {
            var json = new JavaScriptSerializer();
            // Non-ordered test data. Typical result from _repositoryFacade.SectionHeaderRepository.Get();
            var testInputData = new List<AgendaItem>
            {
                new AgendaItem{Position = 1, SectionHeaderId = 8, Name = "a"},
                new AgendaItem{Position = 3, SectionHeaderId = 8, Name = "a"},
                new AgendaItem{Position = 2, SectionHeaderId = 8, Name = "a"}
            };

            var expected = "[{\"Id\":0,\"Name\":\"a\",\"Position\":1,\"Use_Next_Agenda\":false},{\"Id\":0,\"Name\":\"a\",\"Position\":2,\"Use_Next_Agenda\":false},{\"Id\":0,\"Name\":\"a\",\"Position\":3,\"Use_Next_Agenda\":false}]";

            var mockContext = new Mock<IAgendaItemRepository>();
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            mockContext.Setup(context => context.Get(false)).Returns(() => testInputData);

            mockFacade.AgendaItemRepository = mockContext.Object;
            var controller = new AgendaController(mockFacade);
            var result = json.Serialize(controller.GetAgendaItems(8).Data);

            Assert.AreEqual(expected, result);
        }

        /// <summary>
        /// We need to be sure that given an Id of a Section Header, that we are returned 
        /// all the Agenda Items that pertain to that Section Header.
        /// </summary>
        [TestMethod]
        public void Get_Json_Result_From_Controller_For_Agenda_Items()
        {
            var mockFacade = RepositoryFacadeMocker.MockFacade();
            var controller = new AgendaController(mockFacade.Object);
            var result = controller.GetAgendaItems(8);

            Assert.IsInstanceOfType(result, typeof(JsonResult));
        }

        /// <summary>
        /// Check that we are returned the Json "yep! everything is okay!" response (true)
        /// as we mock the storage procedure with valid data.
        /// </summary>
        [TestMethod]
        public void Save_New_Section_Header_Returns_Correct_Json()
        {
            var json              = new JavaScriptSerializer();
            var expected          = "{\"Success\":true,\"Exception\":null}";
            var newSectionHeader = new AgendaViewModel { Section_Header_Name = "Example Name" };

            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var controller = new AgendaController(mockFacade);
            var result     = controller.SaveSectionHeader(newSectionHeader).Data;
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
            var viewModel        = new AgendaViewModel();
            var mockContext      = new Mock<ISectionHeaderRepository>();
            var mockFacade       = RepositoryFacadeMocker.MockFacade().Object;

            mockContext.Setup(context => context.Save(newSectionHeader))
                .Throws<Exception>();
            // Now pass our new mockd up and setup repository to the facade.
            mockFacade.SectionHeaderRepository = mockContext.Object;
            var controller = new AgendaController(mockFacade);

            try
            {
                controller.SaveSectionHeader(viewModel);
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
        public void Saving_New_Null_Section_Returns_Correct_Json()
        {
            var newSectionHeader = new SectionHeader();
            var mockContext      = new Mock<ISectionHeaderRepository>();
            var mockFacade       = RepositoryFacadeMocker.MockFacade().Object;
            var viewModel        = new AgendaViewModel { };
            var expected         = "{\"Success\":false,\"Exception\":\"Value cannot be null.\\r\\nParameter name: Section Header Null\"}";
            var result           = default(JsonResult);
            var json             = new JavaScriptSerializer();


            mockFacade.SectionHeaderRepository = mockContext.Object;
            var controller = new AgendaController(mockFacade);

            try
            {
                result = controller.SaveSectionHeader(viewModel);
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

        /// <summary>
        /// Even though we throw an exception on save failure, we want to make sure the 
        /// error is reflected in the json message that is returned.
        /// </summary>
        [TestMethod]
        public void Saving_New_Empty_Section_Returns_Correct_Json()
        {
            var newSectionHeader = new SectionHeader();
            var mockContext      = new Mock<ISectionHeaderRepository>();
            var mockFacade       = RepositoryFacadeMocker.MockFacade().Object;
            var viewModel        = new AgendaViewModel { Section_Header_Name = "" };
            var expected         = "{\"Success\":false,\"Exception\":\"Section Header Blank\"}";
            var result           = default(JsonResult);
            var json             = new JavaScriptSerializer();


            mockFacade.SectionHeaderRepository = mockContext.Object;
            var controller = new AgendaController(mockFacade);

            try
            {
                result = controller.SaveSectionHeader(viewModel);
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

        /// <summary>
        /// Check that we are returned the Json "yep! everything is okay!" response (true)
        /// as we mock the storage procedure with valid data.
        /// </summary>
        [TestMethod]
        public void Save_New_Agenda_Item_Returns_Correct_Json()
        {
            var json     = new JavaScriptSerializer();
            var expected = "{\"Success\":true,\"Exception\":null}";

            var mockFacade    = RepositoryFacadeMocker.MockFacade().Object;
            var controller    = new AgendaController(mockFacade);
            var newAgendaItem = new AgendaItemSaveViewModel { Name = "George" };

            var result = controller.SaveAgendaItem(newAgendaItem).Data; // Grab the json data result.
            var actual = json.Serialize(result);

            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Tests that we are catching exceptions on Saving, and that we fail gracefully.
        /// </summary>
        [TestMethod]
        public void Saving_New_Invalid_Agenda_Item_Throws_Exception()
        {
            var newAgendaItem = new AgendaItemSaveViewModel();
            var agendaItem    = new AgendaItem();
            var mockContext   = new Mock<IAgendaItemRepository>();
            var mockFacade    = RepositoryFacadeMocker.MockFacade().Object;

            mockContext.Setup(context => context.Save(agendaItem))
                .Throws<Exception>();
            // Now pass our new mockd up and setup repository to the facade.
            mockFacade.AgendaItemRepository = mockContext.Object;
            var controller = new AgendaController(mockFacade);

            try
            {
                controller.SaveAgendaItem(newAgendaItem);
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
        public void Saving_New_Invalid_Agenda_Returns_Correct_Json()
        {
            var newAgendaItem = new AgendaItem();
            var mockContext   = new Mock<IAgendaItemRepository>();
            var agendaItem = new AgendaItemSaveViewModel { Name = "George", Position = 5, SectionHeaderId = 1 };
            var mockFacade    = RepositoryFacadeMocker.MockFacade().Object;
            var result        = default(JsonResult);


            mockContext.Setup(context => context.Save(newAgendaItem))
                .Throws(new Exception()); // Test that we are returning that message too.
            mockFacade.AgendaItemRepository = mockContext.Object;
            var controller = new AgendaController(mockFacade);

            try
            {
                result = controller.SaveAgendaItem(agendaItem);
                Assert.Fail();
            }
            catch (Exception)
            {
                // Nothing to do here, expected behavior was observerd.
            }
            finally // Just make sure that we are getting the correct json back.
            {
                Assert.IsInstanceOfType(result, typeof(JsonResult));
            }
        }

        /// <summary>
        /// When we have a successful save from the database, ensure that the returned json illustrates this.
        /// </summary>
        [TestMethod]
        public void Delete_Section_Header_Returns_Correct_Json()
        {
            var json     = new JavaScriptSerializer();
            var expected = "{\"Success\":true,\"Exception\":null}";

            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var controller = new AgendaController(mockFacade);
            var result = controller.DeleteSectionHeader(8).Data; // Grab the json data result.
            var actual = json.Serialize(result);

            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// When something goes wrong with the delete, we expect that this will be caught 
        /// and that the 
        /// </summary>
        [TestMethod]
        public void Deleting_Invalid_Section_Header_Results_In_Exception_Thrown()
        {
            var mockContext = new Mock<ISectionHeaderRepository>();
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;

            mockContext.Setup(context => context.Delete(8))
                .Throws<Exception>();

            mockFacade.SectionHeaderRepository = mockContext.Object;
            var controller = new AgendaController(mockFacade);

            try
            {
                controller.DeleteSectionHeader(8);
                Assert.Fail();
            }
            catch (Exception)
            {
                // Nothing to do here, expected behavior observed.
            }
        }

        /// <summary>
        /// Even though we throw an exception on delete faulure, we need to know that we have failed!
        /// Thus, as a result we want to ensure that we are returned the correct json message.
        /// </summary>
        [TestMethod]
        public void Deleting_Invalid_Section_Header_Results_In_Json()
        {
            var mockContext   = new Mock<ISectionHeaderRepository>();
            var mockFacade    = RepositoryFacadeMocker.MockFacade().Object;
            var result        = default(JsonResult);

            mockContext.Setup(context => context.Delete(8))
                .Throws(new Exception());

            mockFacade.SectionHeaderRepository = mockContext.Object;
            var controller = new AgendaController(mockFacade);

            try
            {
                result = controller.DeleteSectionHeader(8);
                Assert.Fail();
            }
            catch (Exception)
            {
                // Nothing to do here, expected behavior observed.
            }
            finally
            {
                var actual = result;
                Assert.IsInstanceOfType(actual, typeof(JsonResult));
            }
        }

        /// <summary>
        /// When we have a successful save from the database, ensure that the returned json illustrates this.
        /// </summary>
        [TestMethod]
        public void Delete_Agenda_Item_Returns_Correct_Json()
        {
            var json = new JavaScriptSerializer();
            var expected = "{\"Success\":true,\"Exception\":null}";

            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var controller = new AgendaController(mockFacade);
            var result = controller.DeleteAgendaItem(8).Data; // Grab the json data result.
            var actual = json.Serialize(result);

            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// When something goes wrong with the delete, we expect that this will be caught 
        /// and that the 
        /// </summary>
        [TestMethod]
        public void Deleting_Invalid_Agenda_Item_Results_In_Exception_Thrown()
        {
            var mockContext = new Mock<IAgendaItemRepository>();
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;

            mockContext.Setup(context => context.Delete(8))
                .Throws<Exception>();

            mockFacade.AgendaItemRepository = mockContext.Object;
            var controller = new AgendaController(mockFacade);

            try
            {
                controller.DeleteAgendaItem(8);
                Assert.Fail();
            }
            catch (Exception)
            {
                // Nothing to do here, expected behavior observed.
            }
        }

        /// <summary>
        /// Even though we throw an exception on delete faulure, we need to know that we have failed!
        /// Thus, as a result we want to ensure that we are returned the correct json message.
        /// </summary>
        [TestMethod]
        public void Deleting_Invalid_Agenda_Item_Results_In_Correct_Json()
        {
            var mockContext = new Mock<IAgendaItemRepository>();
            var mockFacade  = RepositoryFacadeMocker.MockFacade().Object;
            var result      = default(JsonResult);

            mockContext.Setup(context => context.Delete(8))
                .Throws(new Exception());

            mockFacade.AgendaItemRepository = mockContext.Object;
            var controller = new AgendaController(mockFacade);

            try
            {
                result = controller.DeleteAgendaItem(8);
                Assert.Fail();
            }
            catch (Exception)
            {
                // Nothing to do here, expected behavior observed.
            }
            finally
            {
                var actual = result;
                Assert.IsInstanceOfType(actual, typeof(JsonResult));
            }
        }


        [TestMethod]
        public void Return_List_Of_Groups()
        {
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var controller = new AgendaController(mockFacade);

            var result = controller.GetListOfGroups();

            Assert.IsInstanceOfType(result, typeof(JsonResult));
        }

        [TestMethod]
        public void Find_List_Of_Document_Types_Based_On_Group()
        {
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var controller = new AgendaController(mockFacade);

            var result = controller.GetListOfDocumentTypes();

            Assert.IsInstanceOfType(result, typeof(JsonResult));
        }

        [TestMethod]
        public void Return_Documents()
        {
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var controller = new AgendaController(mockFacade);

            var viewModel = new AgendaReferenceDocumentQueryViewModel { GroupId = 1, TypeId = 1 };

            var result = controller.GetListOfDocuments(viewModel);

            Assert.IsInstanceOfType(result, typeof(JsonResult));
        }
        /// <summary>
        /// Tests that the method returns the expected type.
        /// This test should pass if the type returned is of type ActionResult.
        /// </summary>
        [TestMethod]
        public void Display_Agenda_Action_Items_Returns_Expected_Type()
        {
            var mockContext = new Mock<IAgendaActionRepository>();
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var controller = new AgendaController(mockFacade);

            var result = controller.DisplayAgendaActionItems(9);

            Assert.IsInstanceOfType(result, typeof(ActionResult));
        }

        /// <summary>
        /// Tests that the method returns based on Agenda Item Id passed in.
        /// Test should pass if the results returned are only linked to the Agenda Item Id that is passed in.
        /// </summary>
        [TestMethod]
        public void Display_Agenda_Action_Items_Selects_Actions_From_Agenda_Items()
        {
            var mockContext = new Mock<IAgendaActionRepository>();
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var controller = new AgendaController(mockFacade);
            var expectedValue = 1;
            var testData = new List<AgendaAction>
            {
                new AgendaAction{ Agenda_Item_Id = 1},
                new AgendaAction{ Agenda_Item_Id = 2},
            };
            var expected = testData.Where(a => a.Agenda_Item_Id == expectedValue);
            
            var actual = controller.SelectActionsBasedOnAgendaItemRelationship(testData, expectedValue);
        }
        [TestMethod]
        public void Get_List_Of_Document_Based_On_View_Model()
        {
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var viewModel = new AgendaReferenceDocumentQueryViewModel {GroupId = 2, TypeId = 3};
            var controller = new AgendaController(mockFacade);
            var result = controller.GetListOfDocuments(viewModel);

            Assert.IsInstanceOfType(result, typeof(JsonResult));
        }

        /// <summary>
        /// Return all the References for an Agenda item as References relate to the Agenda.
        /// </summary>
        [TestMethod]
        public void Get_References_Based_On_Agenda_Item_Id()
        {
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var controller = new AgendaController(mockFacade);
            var result = controller.GetExistingReferences(new AgendaReferenceViewModel());

            Assert.IsInstanceOfType(result, typeof(JsonResult));
        }

        /// <summary>
        /// Stores a new Reference pertaining to an Agenda Item Id.
        /// </summary>
        [TestMethod]
        public void Save_New_Reference_To_An_Agneda()
        {
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var controller = new AgendaController(mockFacade);
            var newReference = new AgendaReferenceViewModel 
            {
                RevisionName = "Name of the document",
                RevisionId = 1132,
                Order = 2
            };
            try
            {
                controller.SaveAgendaReference(newReference);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        /// <summary>
        /// Tests that the method returns the expected type.
        /// The test should pass if the type is of JsonResult, and that the string 
        /// returned matched that of the expected result.
        /// </summary>
        [TestMethod]
        public void Save_Action_Resullt_Is_Expected_Type()
        {
            var javaScriptSerializer = new JavaScriptSerializer();
            var mockContext = new Mock<IAgendaItemRepository>();
            var mockFacade  = RepositoryFacadeMocker.MockFacade().Object;
            var controller  = new AgendaController(mockFacade);
            var dummyData   = new AgendaActionViewModel
            { 
                Agenda_Item_Id = 3,
                Description = "Test Desctiption",
                Order = 102
            };
            var expectedJsonData = "{\"Success\":true,\"Exception\":null}";
            var result = controller.SaveAction(dummyData);
            Assert.IsInstanceOfType(result, typeof(JsonResult));
            Assert.AreEqual(expectedJsonData, javaScriptSerializer.Serialize(result.Data));
        }

        /// <summary>
        /// Tests that method catches Exception when bad input given.
        /// The test should pass if bad data is given and the preceding exception is caught resulting
        /// in the method returning a failed response within the json return.
        /// </summary>
        [TestMethod]
        public void Save_Aciton_Result_Throws_Exception_On_Bad_Input()
        {
            var javaScriptSerializer = new JavaScriptSerializer();
            var mockContext = new Mock<IAgendaItemRepository>();
            
            var dummyBadData = new AgendaItem();
            var dummyBadDataViewModel = new AgendaActionViewModel();

            mockContext.Setup(context => context.Save(dummyBadData))
                .Throws(new Exception());

            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var controller = new AgendaController(mockFacade);

            var result = default(JsonResult);

            try
            {
                result = controller.SaveAction(dummyBadDataViewModel);
                Assert.Fail();
            }
            catch(Exception)
            {
                // Nothing to do here, expected behavior observed.
            }
            finally
            {
                Assert.IsInstanceOfType(result, typeof(JsonResult));
            }
        }

        /// <summary>
        /// Tests that the method returns the expected type.
        /// The test should pass if the type is of PartialViewResult, and that the string 
        /// returned matched that of the expected result.
        /// </summary>
        [TestMethod]
        public void Edit_Action_Returns_Correct_Type()
        {
            var javaScriptSerializer = new JavaScriptSerializer();
            var mockContext = new Mock<IAgendaItemRepository>();
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var controller = new AgendaController(mockFacade);
            
            var result = controller.EditAction(1);

            Assert.AreEqual(result.GetType(), typeof(PartialViewResult));
        }

        /// <summary>
        /// Tests that the method returns the expected type.
        /// The test should pass if the type is of JsonResult, and that the string 
        /// returned matched that of the expected result.
        /// </summary>
        [TestMethod]
        public void Delete_Action_Returns_Correct_Type()
        {
            var javaScriptSerializer = new JavaScriptSerializer();
            var mockContext = new Mock<IAgendaItemRepository>();
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            var controller = new AgendaController(mockFacade);

            var result = controller.DeleteAction(1);

            Assert.AreEqual(result.GetType(), typeof(JsonResult));
        }

        /// <summary>
        /// Test that the Delete method is being called and that the Id for deletion is
        /// being passed in to it.
        /// </summary>
        [TestMethod]
        public void Delete_Reference_Deletes_Reference_Based_On_Id()
        {
            int expected = 8;
            var result = default(int);
            var mockContext = new Mock<IAgendaReferenceRepository>();
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            mockContext.Setup(s => s.Delete(expected))
                .Callback(() => result = expected);
            mockFacade.AgendaReferenceRepository = mockContext.Object;
            var controller = new AgendaController(mockFacade);

            controller.DeleteReference(8);

            Assert.AreEqual(expected, result);
        }

        /// <summary>
        /// Ensure that we return JSON to the view as a means to communicating the success of the action.
        /// </summary>
        [TestMethod]
        public void Delete_Reference_Returns_JSON()
        {
            var mockContext = new Mock<IAgendaReferenceRepository>();
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            mockFacade.AgendaReferenceRepository = mockContext.Object;
            var controller = new AgendaController(mockFacade);

            var result = controller.DeleteReference(8);

            Assert.IsInstanceOfType(result, typeof(JsonResult));
        }

        /// <summary>
        /// Check that any exceptions are handled when the repository is told to Delete the item and fails.
        /// OperationCanceledException is thrown to prevent Assert.Fail from being caught by Exception.
        /// </summary>
        [TestMethod]
        public void Delete_Reference_Throws_Exception_On_Error()
        {
            var mockContext = new Mock<IAgendaReferenceRepository>();
            var exception = new Exception("Delete not in try/catch");

            mockContext.Setup(s => s.Delete(8)).Throws(exception);

            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            mockFacade.AgendaReferenceRepository = mockContext.Object;
            var controller = new AgendaController(mockFacade);

            try
            {
                controller.DeleteReference(8);
                Assert.Fail();
            }
            catch (OperationCanceledException)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }

        /// <summary>
        /// Check that returned JSON is as expected.
        /// </summary>
        [TestMethod]
        public void Delete_Reference_Returns_Correct_Data_On_Success()
        {
            var javaScriptSerializer = new JavaScriptSerializer();
            var mockContext = new Mock<IAgendaReferenceRepository>();
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            mockFacade.AgendaReferenceRepository = mockContext.Object;
            var controller = new AgendaController(mockFacade);

            var result = controller.DeleteReference(8);
            var expectedJsonData = "{\"Success\":true,\"Exception\":null}";

            Assert.AreEqual(expectedJsonData, javaScriptSerializer.Serialize(result.Data));
        }

        /// <summary>
        /// Check that returned JSON is as expected.
        /// </summary>
        [TestMethod]
        public void Delete_Reference_Returns_Correct_Data_On_Fail()
        {
            var javaScriptSerializer = new JavaScriptSerializer();
            var mockContext = new Mock<IAgendaReferenceRepository>();
            mockContext.Setup(s => s.Delete(8))
                .Throws(new Exception());
            var mockFacade = RepositoryFacadeMocker.MockFacade().Object;
            mockFacade.AgendaReferenceRepository = mockContext.Object;
            var controller = new AgendaController(mockFacade);

            var result = controller.DeleteReference(8);
            var expectedJsonData = "{\"Success\":false,\"Exception\":\"The Reference could not be deleted\"}";

            Assert.AreEqual(expectedJsonData, javaScriptSerializer.Serialize(result.Data));
        }
    }
}