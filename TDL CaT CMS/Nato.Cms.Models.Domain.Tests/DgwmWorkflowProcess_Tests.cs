using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Models.Domain.DGWMWorkflow;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Models.Domain.Tests.MockModels;
using Nato.Cms.Common.Mail;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.DGWM;

namespace Nato.Cms.Models.Domain.Tests
{
    [TestClass]
    public class DgwmWorkflowProcessTests
    {
        /// <summary>
        /// Retrieve a new document object, containing the id provided
        /// </summary>
        /// <param name="id">Id provided for the new document</param>
        /// <returns>A new document object, containing the id provided</returns>
        private ImsDocument GetDocument(int id)
        {
            var newDocument = new ImsDocument("FFFF", new Nation("Test nation", 3), new PaperDocumentType("Test document", true), id);
            var meeting = new Meeting(It.IsAny<int>(), DateTime.UtcNow, DateTime.UtcNow.AddDays(1), new CapabilityTeam("test"));

            var revision = new Revision(It.IsAny<int>(), meeting, new Classification("test", true), new Releasability("Test Releasability"), It.IsAny<Document>(), It.IsAny<int>());

            revision.SetToApproved(DateTime.UtcNow);

            newDocument.Revisions.Add(revision);

            return newDocument;
        }

        /// <summary>
        /// Test that providing a null object to the constructor throws an argument null exception
        /// </summary>
        [TestMethod]
        public void TestConstructorWorkflowProcessNullDocument()
        {
            try
            {
                var doc = default(ImsDocument);
                var workflow = new DgwmWorkflowProcess(doc, UserModels.GetValidUser(), It.IsAny<INotificationService>());
                Assert.Fail(); //If the test has got this far, the argument null exception was not thrown. Fail.
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("document", ex.ParamName);
            }
        }

        /// <summary>
        /// Test that providing review lines with a null review line throws an argument null exception
        /// </summary>
        [TestMethod]
        public void TestAmmendReviewLinesNullReviewLines()
        {

            var document = GetDocument(666);
            try
            {
                var workflowProcess = new DgwmWorkflowProcess(document, UserModels.GetValidUser(), It.IsAny<INotificationService>());
                var reviewLines = new List<DgwmWorkflowReviewLine>();
                reviewLines.Add(new DgwmWorkflowReviewLine(DgwmReviewerType.DeputyDirector));
                reviewLines.Add(null);
                workflowProcess.AmmendReviewerLines(reviewLines);
                Assert.Fail();
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("reviewLines", ex.ParamName);
            }
        }

        /// <summary>
        /// Test that providing amended review lines copies them as expected
        /// </summary>
        [TestMethod]
        public void TestAmmendReviewLines()
        {
            var document = GetDocument(666);
            var workflowProcess = new DgwmWorkflowProcess(document, UserModels.GetValidUser(), It.IsAny<INotificationService>());
            var reviewLines = new List<DgwmWorkflowReviewLine>();
            reviewLines.Add(new DgwmWorkflowReviewLine(DgwmReviewerType.DeputyDirector));
            workflowProcess.AmmendReviewerLines(reviewLines);
            CollectionAssert.AreEqual(reviewLines, workflowProcess.Workflow.ReviewerLines.ToList());
        }

        /// <summary>
        /// Ensure that the user gets a notification within the system
        /// </summary>
        [TestMethod]
        public void AssignActiveReviewer_SendsNotification_CheckSendNotificationIsCalled()
        {
            var methodWasCalled = false;
            var mockNotificationSerivce = new Mock<INotificationService>();
            mockNotificationSerivce.Setup(notificationService => notificationService
                .SendNotification(It.IsAny<User>(), It.IsAny<Group>(), Notification.Categories.Action, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()))
                .Callback(() => methodWasCalled = true);
            var documentWorkflowProcess = new DgwmWorkflowProcess(GetDocument(123), UserModels.GetValidUser(), mockNotificationSerivce.Object);

            documentWorkflowProcess.AssignActiveReviewer(It.IsAny<int>());

            Assert.IsTrue(methodWasCalled);
        }

        /// <summary>
        /// Test that providing a null object to the ConstrucTDefaultReviewersFromGlobalRoles method throws
        /// an argument null exception.
        /// </summary>
        [TestMethod]
        public void TestNullGlobalRolesList()
        {
            var mockNotificationSerivce = GetMockNotificationService();
            var documentWorkflowProcess = new DgwmWorkflowProcess(GetDocument(123), UserModels.GetValidUser(), mockNotificationSerivce.Object);
            try
            {
                documentWorkflowProcess.ConstructDefaultReviewersFromGlobalRoles(null);
                Assert.Fail("Argument Null Exception not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("globalRoles", ex.ParamName);
            }
        }

        /// <summary>
        /// Test that providing a null role element in the list provided to the ConstructDefaultREviewersFromGlobalRoles
        /// method throws an argument null exception.
        /// </summary>
        [TestMethod]
        public void TestNullGlobalRolesElement()
        {
            var mockNotificationService = GetMockNotificationService();
            var documentWorkflowProcess = new DgwmWorkflowProcess(GetDocument(123), UserModels.GetValidUser(), mockNotificationService.Object);
            var globalRoles = new List<CmsGlobalRole>();
            globalRoles.Add(new CmsGlobalRole(23));
            globalRoles.Add(new CmsGlobalRole(33));
            globalRoles.Add(null);
            try
            {
                documentWorkflowProcess.ConstructDefaultReviewersFromGlobalRoles(globalRoles);
                Assert.Fail("Argument Null Exception not thrown.");
            }
            catch (ArgumentNullException ex)
            {
                Assert.AreEqual("globalRoles", ex.ParamName);
            }
        }

        /// <summary>
        /// Test that providing a global role list that does not contain a deputy director throws an exception.
        /// </summary>
        [TestMethod]
        public void TestNullDeputyDirector()
        {
            var mockNotificationService = GetMockNotificationService();
            var documentWorkflowProcess = new DgwmWorkflowProcess(GetDocument(123), UserModels.GetValidUser(), mockNotificationService.Object);
            var globalRoles = new List<CmsGlobalRole>()
            {
                (new CmsGlobalRole(99999) {Role = GlobalRole.Director}),
                (new CmsGlobalRole(92349234) {Role = GlobalRole.NationalCoViceChairman})
            };
            try
            {
                documentWorkflowProcess.ConstructDefaultReviewersFromGlobalRoles(globalRoles);
                Assert.Fail("Argument Exception not thrown.");
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual("No Deputy Director Global Role associated.", ex.Message);
            }
        }

        /// <summary>
        /// Test that providing a global role list that does not contain a director throws an exception.
        /// </summary>
        [TestMethod]
        public void TestNullDirector()
        {
            var mockNotificationService = GetMockNotificationService();
            var documentWorkflowProcess = new DgwmWorkflowProcess(GetDocument(123), UserModels.GetValidUser(), mockNotificationService.Object);
            var globalRoles = new List<CmsGlobalRole>()
            {
                (new CmsGlobalRole(99999) {Role = GlobalRole.DeputyDirector}),
                (new CmsGlobalRole(92349234) {Role = GlobalRole.NationalCoViceChairman})
            };
            try
            {
                documentWorkflowProcess.ConstructDefaultReviewersFromGlobalRoles(globalRoles);
                Assert.Fail("Argument Exception not thrown.");
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual("No Director Global Role associated.", ex.Message);
            }
        }

        /// <summary>
        /// Test that providing a global role list that does not contain a National Co Vice Chairman throws an exception.
        /// </summary>
        [TestMethod]
        public void TestNullNationalCoViceChairman()
        {
            var mockNotificationService = GetMockNotificationService();
            var documentWorkflowProcess = new DgwmWorkflowProcess(GetDocument(123), UserModels.GetValidUser(), mockNotificationService.Object);
            var globalRoles = new List<CmsGlobalRole>()
            {
                (new CmsGlobalRole(99999) {Role = GlobalRole.DeputyDirector}),
                (new CmsGlobalRole(92349234) {Role = GlobalRole.Director})
            };
            try
            {
                documentWorkflowProcess.ConstructDefaultReviewersFromGlobalRoles(globalRoles);
                Assert.Fail("Argument Exception not thrown.");
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual("No National Co Vice Chairman Global Role associated.", ex.Message);
            }
        }

        /// <summary>
        /// Test that providing a list of default roles assocates them, if they pass validation.
        /// </summary>
        [TestMethod]
        public void TestDefaultRolesAssociation()
        {
            var mockNotificationService = GetMockNotificationService();
            var documentWorkflowProcess = new DgwmWorkflowProcess(GetDocument(123), UserModels.GetValidUser(), mockNotificationService.Object);
            var globalRoles = new List<CmsGlobalRole>()
            {
                (new CmsGlobalRole(99999) {Role = GlobalRole.DeputyDirector,UserId = UserModels.GetValidUser().Id}),
                (new CmsGlobalRole(92349234) {Role = GlobalRole.Director, UserId = UserModels.GetValidUser().Id}),
                (new CmsGlobalRole(29349234) {Role = GlobalRole.NationalCoViceChairman, UserId = UserModels.GetValidUser().Id})
            };

                documentWorkflowProcess.ConstructDefaultReviewersFromGlobalRoles(globalRoles);
                Assert.IsTrue(documentWorkflowProcess.Workflow.ReviewerLines
                    .Any(r => r.ReviewerType == DgwmReviewerType.DeputyDirector && r.ReviewerId == UserModels.GetValidUser().Id));

                documentWorkflowProcess.ConstructDefaultReviewersFromGlobalRoles(globalRoles);
                Assert.IsTrue(documentWorkflowProcess.Workflow.ReviewerLines
                    .Any(r => r.ReviewerType == DgwmReviewerType.Director && r.ReviewerId == UserModels.GetValidUser().Id));

                documentWorkflowProcess.ConstructDefaultReviewersFromGlobalRoles(globalRoles);
                Assert.IsTrue(documentWorkflowProcess.Workflow.ReviewerLines
                    .Any(r => r.ReviewerType == DgwmReviewerType.NationalCoViceChairman && r.ReviewerId == UserModels.GetValidUser().Id));


        }

        /// <summary>
        /// Get a new instance of the mock Notification Service
        /// </summary>
        /// <returns></returns>
        private Mock<INotificationService> GetMockNotificationService()
        {
            var mockNotificationSerivce = new Mock<INotificationService>();
            mockNotificationSerivce.Setup(notificationService => notificationService
                .SendNotification(It.IsAny<User>(), It.IsAny<Group>(), Notification.Categories.Action,
                    It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()));
            return mockNotificationSerivce;
        }
    }
}
