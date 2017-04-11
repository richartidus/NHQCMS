using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Models.Tests.MockModels;
using Nato.Cms.Domain.Services.DGWM;

namespace Nato.Cms.Domain.Services.Tests.DGWM
{
    /// <summary>
    /// Unit tests for <see cref="DgwmWorkflowProcess"/>.
    /// </summary>
    [TestClass]
    public class DgwmWorkflowProcessTests
    {
        /// <summary>
        /// Test that providing a null object to the constructor throws an argument null exception
        /// </summary>
        [TestMethod]
        public void TestConstructorWorkflowProcessNullDocument()
        {
            try
            {
                var doc = default(ImsDocument);
                var workflow = new DgwmWorkflowProcess(doc, UserModels.GetValidUser());
                Assert.Fail(); // If the test has got this far, the argument null exception was not thrown. Fail.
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
                var workflowProcess = new DgwmWorkflowProcess(document, UserModels.GetValidUser());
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
            var workflowProcess = new DgwmWorkflowProcess(document, UserModels.GetValidUser());
            var reviewLines = new List<DgwmWorkflowReviewLine>();
            reviewLines.Add(new DgwmWorkflowReviewLine(DgwmReviewerType.DeputyDirector));
            workflowProcess.AmmendReviewerLines(reviewLines);
            CollectionAssert.AreEqual(reviewLines, workflowProcess.Workflow.ReviewerLines.ToList());
        }

        /// <summary>
        /// Test that providing a null object to the ConstrucTDefaultReviewersFromGlobalRoles method throws
        /// an argument null exception.
        /// </summary>
        [TestMethod]
        public void TestNullGlobalRolesList()
        {
            var mockNotificationSerivce = GetMockNotificationService();
            var documentWorkflowProcess = new DgwmWorkflowProcess(GetDocument(123), UserModels.GetValidUser());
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
            var documentWorkflowProcess = new DgwmWorkflowProcess(GetDocument(123), UserModels.GetValidUser());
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
            var documentWorkflowProcess = new DgwmWorkflowProcess(GetDocument(123), UserModels.GetValidUser());
            var globalRoles = new List<CmsGlobalRole>()
            {
                new CmsGlobalRole(99999) { Role = GlobalRole.Director },
                new CmsGlobalRole(92349234) { Role = GlobalRole.NationalCoViceChairman }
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
            var documentWorkflowProcess = new DgwmWorkflowProcess(GetDocument(123), UserModels.GetValidUser());
            var globalRoles = new List<CmsGlobalRole>()
            {
                new CmsGlobalRole(99999) { Role = GlobalRole.DeputyDirector },
                new CmsGlobalRole(92349234) { Role = GlobalRole.NationalCoViceChairman }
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
            var documentWorkflowProcess = new DgwmWorkflowProcess(GetDocument(123), UserModels.GetValidUser());
            var globalRoles = new List<CmsGlobalRole>()
            {
                new CmsGlobalRole(99999) { Role = GlobalRole.DeputyDirector },
                new CmsGlobalRole(92349234) { Role = GlobalRole.Director }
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
            var documentWorkflowProcess = new DgwmWorkflowProcess(GetDocument(123), UserModels.GetValidUser());
            var globalRoles = new List<CmsGlobalRole>()
            {
                new CmsGlobalRole(99999) { Role = GlobalRole.DeputyDirector, User = UserModels.GetValidUser() },
                new CmsGlobalRole(92349234) { Role = GlobalRole.Director, User = UserModels.GetValidUser() },
                new CmsGlobalRole(29349234)
                {
                    Role = GlobalRole.NationalCoViceChairman,
                    User = UserModels.GetValidUser()
                }
            };

            documentWorkflowProcess.ConstructDefaultReviewersFromGlobalRoles(globalRoles);
            Assert.IsTrue(
                documentWorkflowProcess.Workflow.ReviewerLines
                    .Any(
                        r =>
                            r.ReviewerType == DgwmReviewerType.DeputyDirector &&
                            r.Reviewer.Id == UserModels.GetValidUser().Id));

            documentWorkflowProcess.ConstructDefaultReviewersFromGlobalRoles(globalRoles);
            Assert.IsTrue(
                documentWorkflowProcess.Workflow.ReviewerLines
                    .Any(
                        r => r.ReviewerType == DgwmReviewerType.Director && r.Reviewer.Id == UserModels.GetValidUser().Id));

            documentWorkflowProcess.ConstructDefaultReviewersFromGlobalRoles(globalRoles);
            Assert.IsTrue(
                documentWorkflowProcess.Workflow.ReviewerLines
                    .Any(
                        r =>
                            r.ReviewerType == DgwmReviewerType.NationalCoViceChairman &&
                            r.Reviewer.Id == UserModels.GetValidUser().Id));
        }

        /// <summary>
        /// Ensures <see cref="DgwmWorkflowProcess.RetractReview"/> correctly retracts when there
        /// is a previous <see cref="DgwmWorkflowReviewLine"/> to retract to.
        /// </summary>
        [TestMethod]
        public void RetractReview_HasPreviousReview_Retracts()
        {
            // Arrange: Create the workflow to perform the retract on.
            var workflow = new DgwmWorkflow(DocumentModels.GetValidImsmDocument(), UserModels.GetValidUser());

            // Arrange: Create the previous reviewer that should become the new reviewer after retracting.
            var previousReviewerLine = new DgwmWorkflowReviewLine(
                DgwmReviewerType.Contributor,
                DgwmWorkflowReviewLineState.Approved,
                UserModels.GetValidUser())
            {
                Workflow = workflow,
                Order = 1
            };

            // Arrange: Create the current reviewer who the review will be retracted from.
            var currentReviewerLine = new DgwmWorkflowReviewLine(
                DgwmReviewerType.Contributor,
                DgwmWorkflowReviewLineState.Reviewing,
                UserModels.GetValidUser())
            {
                Workflow = workflow,
                Order = 2
            };

            // Arrange: Add the reviewers to the workflow and create the process object.
            workflow.ReviewerLines = new[] { previousReviewerLine, currentReviewerLine };
            var workflowProcess = new DgwmWorkflowProcess(workflow);

            // Act.
            workflowProcess.RetractReview();

            // Assert.
            Assert.AreEqual(previousReviewerLine, workflowProcess.Workflow.GetReviewingReviewLine());
        }

        /// <summary>
        /// Ensures <see cref="DgwmWorkflowProcess.RetractReview"/> throws if there is no previous
        /// <see cref="DgwmWorkflowReviewLine"/> to retract to.
        /// </summary>
        [TestMethod]
        public void RetractReview_NoPreviousReview_Throws()
        {
            // Arrange: Create the workflow to perform the retract on.
            var workflow = new DgwmWorkflow(DocumentModels.GetValidImsmDocument(), UserModels.GetValidUser());

            // Arrange: Create the current reviewer who the review will be retracted from.
            var singleReviewLine = new DgwmWorkflowReviewLine(
                DgwmReviewerType.Contributor,
                DgwmWorkflowReviewLineState.Reviewing,
                UserModels.GetValidUser())
            {
                Workflow = workflow,
                Order = 1
            };

            // Arrange: Add the reviewer to the workflow and create the process object.
            workflow.ReviewerLines = new[] { singleReviewLine };
            var workflowProcess = new DgwmWorkflowProcess(workflow);

            // Act and assert.
            try
            {
                workflowProcess.RetractReview();
                Assert.Fail($"{nameof(RetractReviewException)} not thrown.");
            }
            catch (RetractReviewException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Ensures <see cref="DgwmWorkflowProcess.RetractReview"/> throws if there is no current
        /// <see cref="DgwmWorkflowReviewLine"/> to retract from.
        /// </summary>
        [TestMethod]
        public void RetractReview_NoCurrentReview_Throws()
        {
            // Arrange: Create the workflow to perform the retract on.
            var workflow = new DgwmWorkflow(DocumentModels.GetValidImsmDocument(), UserModels.GetValidUser());

            // Arrange: Create a review line that has already finished their review (i.e. the workflow has finished).
            var singleReviewLine = new DgwmWorkflowReviewLine(
                DgwmReviewerType.Contributor,
                DgwmWorkflowReviewLineState.Approved,
                UserModels.GetValidUser())
            {
                Workflow = workflow,
                Order = 1
            };

            // Arrange: Add the completed review line to the workflow and create the process object.
            workflow.ReviewerLines = new[] { singleReviewLine };
            var workflowProcess = new DgwmWorkflowProcess(workflow);

            // Act and assert.
            try
            {
                workflowProcess.RetractReview();
                Assert.Fail($"{nameof(RetractReviewException)} not thrown.");
            }
            catch (RetractReviewException)
            {
                // Expected.
            }
        }

        /// <summary>
        /// Get a new instance of the mock Notification Service
        /// </summary>
        /// <returns></returns>
        private Mock<INotificationService> GetMockNotificationService()
        {
            var mockNotificationSerivce = new Mock<INotificationService>();
            mockNotificationSerivce.Setup(
                notificationService => notificationService
                    .SendNotification(
                        It.IsAny<User>(),
                        It.IsAny<Group>(),
                        Notification.Categories.Action,
                        It.IsAny<string>(),
                        It.IsAny<string>(),
                        It.IsAny<string>(),
                        It.IsAny<int>()));
            return mockNotificationSerivce;
        }

        /// <summary>
        /// Retrieve a new document object, containing the id provided
        /// </summary>
        /// <param name="id">Id provided for the new document</param>
        /// <returns>A new document object, containing the id provided</returns>
        private ImsDocument GetDocument(int id)
        {
            var newDocument = new Ac322Document(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<Ac322DocumentSubType>(),
                It.IsAny<Community>(),
                It.IsAny<Group>(),
                It.IsAny<User>(),
                It.IsAny<string>(),
                It.IsAny<DocumentOwner>(),
                It.IsAny<DocumentType>(),
                1234);

            var meeting = new Meeting(
                It.IsAny<int>(),
                DateTime.UtcNow,
                DateTime.UtcNow.AddDays(1),
                new Group("test"));

            var revision = newDocument.NewRevision(
                new Classification("Test Classification"),
                new Releasability("Test Releasability"));

            revision = new Revision(
                It.IsAny<int>(),
                meeting,
                new Classification("test"),
                new Releasability("Test Releasability"),
                It.IsAny<Document>(),
                It.IsAny<int>());

            revision.SetToApproved(DateTime.UtcNow);

            return newDocument;
        }
    }
}
