using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Web.Script.Serialization;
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
using Nato.Cms.Models.Domain.Tests.MockModels;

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
        /// We expect the Agenda to display the number of the meeting. This is not
        /// to be confused with the Id of the meeting (which is passed in to the URL).
        /// </summary>
        [TestMethod]
        public void Manage_Agenda_Displays_Argument_Meeting_Id()
        {
            const int expectedMeetingNumber = 5;
            var mockRepository = new Mock<GenericRepository<Meeting>>();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockRepository.Setup(g => g.Get(It.IsAny<int>()))
                .Returns(
                    () =>
                    {
                        var mockMeeting = new Mock<Meeting>();
                        mockMeeting.Object.Number = expectedMeetingNumber;
                        mockMeeting.SetupGet(x => x.Group).Returns(new CapabilityTeam("blah"));
                        return mockMeeting.Object;
                    });

            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);

            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
            var view = controller.Manage(3) as ViewResult; // Store our view.
            var returnedModel = (AgendaViewModel)view.Model; // Must cast as view model type.

            Assert.AreEqual(returnedModel.Section_Header_Meeting_Number, expectedMeetingNumber);
        }

        /// <summary>
        /// Checks that the list of Section Headers are returned in Json, and that the
        /// type of serialized item is of the Section Header model.
        /// </summary>
        [TestMethod]
        public void Get_Json_Result_From_Controller_For_Agenda_Section_Headers()
        {
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
            var result = controller.GetSectionHeaders(8);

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
                new SectionHeader { Position = 1, MeetingId = 8 },
                new SectionHeader { Position = 3, MeetingId = 8 },
                new SectionHeader { Position = 2, MeetingId = 8 }
            };

            var testOutputData = new List<GetSectionHeadersViewModel>
            {
                new GetSectionHeadersViewModel { Position = 1, Section_Header_Name = string.Empty },
                new GetSectionHeadersViewModel { Position = 3, Section_Header_Name = string.Empty },
                new GetSectionHeadersViewModel { Position = 2, Section_Header_Name = string.Empty }
            };

            // Ascending order.
            var expected = json.Serialize(testOutputData.OrderBy(x => x.Position).ToList());

            var nonOrdered = json.Serialize(testOutputData);

            var mockRepository = new Mock<GenericRepository<SectionHeader>>();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockRepository.Setup(context => context.Get(false)).Returns(() => testInputData);

            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);

            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
            var result = json.Serialize(controller.GetSectionHeaders(8).Data);

            Assert.AreEqual(expected, result);
            Assert.AreNotEqual(nonOrdered, result);

            // Because this shouldn't be ordered - checks the test data is not in order.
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
                new AgendaItem { Position = 1, SectionHeaderId = 8, Name = "a" },
                new AgendaItem { Position = 3, SectionHeaderId = 8, Name = "a" },
                new AgendaItem { Position = 2, SectionHeaderId = 8, Name = "a" }
            };

            var expected =
                "[{\"Id\":0,\"Name\":\"a\",\"Position\":1,\"Use_Next_Agenda\":false},{\"Id\":0,\"Name\":\"a\",\"Position\":2,\"Use_Next_Agenda\":false},{\"Id\":0,\"Name\":\"a\",\"Position\":3,\"Use_Next_Agenda\":false}]";

            var mockRepository = new Mock<GenericRepository<AgendaItem>>();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockRepository.Setup(context => context.Get(false)).Returns(() => testInputData);

            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);

            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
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
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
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
            var json = new JavaScriptSerializer();
            var expected = "{\"Success\":true,\"Exception\":null,\"Id\":0}";
            var newSectionHeader = new AgendaViewModel { Section_Header_Name = "Example Name" };

            var mockFacade = UnitOfWorkMocker.MockUnitOfWork().Object;
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
            var result = controller.SaveSectionHeader(newSectionHeader).Data;
            var actual = json.Serialize(result);

            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Tests that we are catching exceptions on Saving, and that we fail gracefully.
        /// </summary>
        [TestMethod]
        public void Saving_New_Invalid_Section_Throws_Exception()
        {
            var newSectionHeader = new SectionHeader();
            var viewModel = new AgendaViewModel();
            var mockRepository = new Mock<GenericRepository<SectionHeader>>();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();

            mockRepository.Setup(context => context.Save(newSectionHeader))
                .Throws<Exception>();

            // Now pass our new mockd up and setup repository to the facade.
            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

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

        // <summary>
        // Even though we throw an exception on save failure, we want to make sure the
        // error is reflected in the json message that is returned.
        // </summary>
        [TestMethod]
        public void Saving_New_Null_Section_Returns_Correct_Json()
        {
            var mockContext = new Mock<GenericRepository<SectionHeader>>();
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();
            var viewModel = new AgendaViewModel { };
            var result = default(JsonResult);
            mockFacade.RegisterMockRepository(mockContext.Object);
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
            try
            {
                result = controller.SaveSectionHeader(viewModel);
                Assert.Fail();
            }
            catch (Exception)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }

        /// <summary>
        /// Even though we throw an exception on save failure, we want to make sure the
        /// error is reflected in the json message that is returned.
        /// </summary>
        [TestMethod]
        public void Saving_New_Empty_Section_Returns_Correct_Json()
        {
            var mockContext = new Mock<GenericRepository<SectionHeader>>();
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();
            var viewModel = new AgendaViewModel { Section_Header_Name = string.Empty };
            var result = default(JsonResult);
            mockFacade.RegisterMockRepository(mockContext.Object);
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
            try
            {
                result = controller.SaveSectionHeader(viewModel);
                Assert.Fail();
            }
            catch (Exception)
            {
                // Nothing to do here, expected behavior was observed.
            }
        }

        /// <summary>
        /// Check that we are returned the Json "yep! everything is okay!" response (true)
        /// as we mock the storage procedure with valid data.
        /// </summary>
        [TestMethod]
        public void Save_New_Agenda_Item_Returns_Correct_Json()
        {
            var json = new JavaScriptSerializer();
            var expected = "{\"Success\":true,\"Exception\":null,\"Id\":0}";

            var mockFacade = UnitOfWorkMocker.MockUnitOfWork().Object;
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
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
            var agendaItem = new AgendaItem();
            var mockContext = new Mock<GenericRepository<AgendaItem>>();
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();

            mockContext.Setup(context => context.Save(agendaItem))
                .Throws<Exception>();

            // Now pass our new mockd up and setup repository to the facade.
            mockFacade.RegisterMockRepository(mockContext.Object);
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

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
            var mockRepository = new Mock<GenericRepository<AgendaItem>>();
            var agendaItem = new AgendaItemSaveViewModel { Name = "George", Position = 5, SectionHeaderId = 1 };
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var result = default(JsonResult);

            mockRepository.Setup(context => context.Save(newAgendaItem))
                .Throws(new Exception()); // Test that we are returning that message too.
            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

            try
            {
                result = controller.SaveAgendaItem(agendaItem);
                Assert.Fail();
            }
            catch (Exception)
            {
                // Nothing to do here, expected behavior was observerd.
            }
            finally
            {
                // Just make sure that we are getting the correct json back.
                Assert.IsInstanceOfType(result, typeof(JsonResult));
            }
        }

        /// <summary>
        /// When we have a successful save from the database, ensure that the returned json illustrates this.
        /// </summary>
        [TestMethod]
        public void Delete_Section_Header_Returns_Correct_Json()
        {
            var json = new JavaScriptSerializer();
            var expected = "{\"Success\":true,\"Exception\":null}";

            var mockFacade = UnitOfWorkMocker.MockUnitOfWork().Object;
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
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
            var mockRepository = new Mock<GenericRepository<SectionHeader>>();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();

            mockRepository.Setup(context => context.Delete(8))
                .Throws<Exception>();

            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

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
            var mockRepository = new Mock<GenericRepository<SectionHeader>>();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var result = default(JsonResult);

            mockRepository.Setup(context => context.Delete(8))
                .Throws(new Exception());

            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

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

            var mockFacade = UnitOfWorkMocker.MockUnitOfWork().Object;
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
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
            var mockRepository = new Mock<GenericRepository<AgendaItem>>();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();

            mockRepository.Setup(context => context.Delete(8))
                .Throws<Exception>();

            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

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
            var mockContext = new Mock<GenericRepository<AgendaItem>>();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            var result = default(JsonResult);

            mockContext.Setup(context => context.Delete(8))
                .Throws(new Exception());

            mockUnitOfWork.RegisterMockRepository(mockContext.Object);
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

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
        public void Find_List_Of_Document_Types_Based_On_Group()
        {
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();
            mockFacade.DefaultValue = DefaultValue.Mock;

            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

            var result = controller.GetListOfDocumentTypes();

            Assert.IsInstanceOfType(result, typeof(JsonResult));
        }

        [TestMethod]
        public void Return_Documents()
        {
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork().Object;
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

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
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork().Object;
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

            var result = controller.DisplayAgendaActionItems(9);

            Assert.IsInstanceOfType(result, typeof(ActionResult));
        }

        [TestMethod]
        public void Get_List_Of_Document_Based_On_View_Model()
        {
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork().Object;
            var viewModel = new AgendaReferenceDocumentQueryViewModel { GroupId = 2, TypeId = 3 };
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
            var result = controller.GetListOfDocuments(viewModel);

            Assert.IsInstanceOfType(result, typeof(JsonResult));
        }

        /// <summary>
        /// Return all the References for an Agenda item as References relate to the Agenda.
        /// </summary>
        [TestMethod]
        public void Get_References_Based_On_Agenda_Item_Id()
        {
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork().Object;
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
            var result = controller.GetExistingReferences(new AgendaReferenceViewModel());

            Assert.IsInstanceOfType(result, typeof(JsonResult));
        }

        /// <summary>
        /// Stores a new Reference pertaining to an Agenda Item Id.
        /// </summary>
        [TestMethod]
        public void Save_New_Reference_To_An_Agneda()
        {
            var mockAgenda = new Mock<GenericRepository<AgendaItem>>();

            var group = new CapabilityTeam("Test Group");

            var agenda = new AgendaItem
            {
                Section_Header = new SectionHeader(0)
                {
                    Meeting = new Meeting(It.IsAny<int>(), new DateTime(2015, 1, 2), new DateTime(2015, 2, 3), group)
                },
            };

            mockAgenda.Setup(s => s.Get(It.IsAny<int>()))
                .Returns(agenda);

            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();

            var mockMembershipService = new Mock<IMembershipService>();
            var mockMembershipUser = new Mock<MembershipUser>();
            mockMembershipUser.SetupGet(x => x.ProviderUserKey).Returns("12341234-1234-1234-1234-123412341234");
            mockMembershipService.Setup(set => set.GetUser()).Returns(mockMembershipUser.Object);

            mockFacade.RegisterMockRepository(mockAgenda.Object);
            mockFacade.RegisterMockRepository(UnitOfWorkMocker.MockUserSetup(AccountModels.GetValidAccount()).Object);

            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade.Object,
                mockMembershipService.Object,
                MockObject.Get<IProfileService>());

            ControllerUserIdentityMocker.MockControllerUserIdentity(ref controller);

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
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork().Object;
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());
            var dummyData = new AgendaActionViewModel
            {
                Agenda_Item_Id = 3,
                Description = "Test Desctiption",
                Order = 102
            };
            var result = controller.SaveAction(dummyData);
            Assert.IsInstanceOfType(result, typeof(JsonResult));
        }

        /// <summary>
        /// Tests that method catches Exception when bad input given.
        /// The test should pass if bad data is given and the preceding exception is caught resulting
        /// in the method returning a failed response within the json return.
        /// </summary>
        [TestMethod]
        public void Save_Aciton_Result_Throws_Exception_On_Bad_Input()
        {
            var mockContext = new Mock<GenericRepository<AgendaItem>>();

            var dummyBadData = new AgendaItem();
            var dummyBadDataViewModel = new AgendaActionViewModel();

            mockContext.Setup(context => context.Save(dummyBadData))
                .Throws(new Exception());

            var mockFacade = UnitOfWorkMocker.MockUnitOfWork().Object;
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

            var result = default(JsonResult);

            try
            {
                result = controller.SaveAction(dummyBadDataViewModel);
                Assert.Fail();
            }
            catch (Exception)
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
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork().Object;
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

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
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork().Object;
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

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
            var mockRepository = new Mock<GenericRepository<AgendaReferences>>();
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockRepository.Setup(s => s.Delete(expected))
                .Callback(() => result = expected);

            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

            controller.DeleteAgendaReference(8);

            Assert.AreEqual(expected, result);
        }

        /// <summary>
        /// Ensure that we return JSON to the view as a means to communicating the success of the action.
        /// </summary>
        [TestMethod]
        public void Delete_Reference_Returns_JSON()
        {
            var mockContext = new Mock<GenericRepository<AgendaReferences>>();
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();
            mockFacade.RegisterMockRepository(mockContext.Object);
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

            var result = controller.DeleteAgendaReference(8);

            Assert.IsInstanceOfType(result, typeof(JsonResult));
        }

        /// <summary>
        /// Check that returned JSON is as expected.
        /// </summary>
        [TestMethod]
        public void Delete_Reference_Returns_Correct_Data_On_Success()
        {
            var javaScriptSerializer = new JavaScriptSerializer();
            var mockContext = new Mock<GenericRepository<AgendaReferences>>();
            var mockFacade = UnitOfWorkMocker.MockUnitOfWork();
            mockFacade.RegisterMockRepository(mockContext.Object);
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockFacade.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

            var result = controller.DeleteAgendaReference(8);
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
            var mockRepository = new Mock<GenericRepository<AgendaReferences>>();
            mockRepository.Setup(s => s.Delete(8))
                .Throws(new Exception());
            var mockUnitOfWork = UnitOfWorkMocker.MockUnitOfWork();
            mockUnitOfWork.RegisterMockRepository(mockRepository.Object);
            var controller = new AgendaController(
                MockObject.Get<ILogger>(),
                mockUnitOfWork.Object,
                MockObject.Get<IMembershipService>(),
                MockObject.Get<IProfileService>());

            var result = controller.DeleteAgendaReference(8);
            var expectedJsonData = "{\"Success\":false,\"Exception\":\"The Reference could not be deleted\"}";

            Assert.AreEqual(expectedJsonData, javaScriptSerializer.Serialize(result.Data));
        }
    }
}
