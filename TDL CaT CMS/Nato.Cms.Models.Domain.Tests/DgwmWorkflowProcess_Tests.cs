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
                1234
                );
            
            var meeting = new Meeting(It.IsAny<int>(), DateTime.UtcNow, DateTime.UtcNow.AddDays(1), new CapabilityTeam("test"));

            var revision = newDocument.NewRevision(new Classification("Test Classification", true), new Releasability("Test Releasability"));

            revision = new Revision(It.IsAny<int>(), meeting, new Classification("test", true), new Releasability("Test Releasability"), It.IsAny<Document>(), It.IsAny<int>());

            revision.SetToApproved(DateTime.UtcNow);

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
            var newDocument = new Ac322Document(2015, 0, Ac322DocumentSubType.Notice, new Community("a", "a"), new NhqGroup(), new User(), "d", new Nation("Test nation", 3), new PaperDocumentType("Test document", true));
            var mockNotificationSerivce = new Mock<INotificationService>();
            mockNotificationSerivce.Setup(notificationService => notificationService
                .SendNotification(It.IsAny<User>(), It.IsAny<Group>(), Notification.Categories.Action, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()))
                .Callback(() => methodWasCalled = true);
            var documentWorkflowProcess = new DgwmWorkflowProcess(GetDocument(123), UserModels.GetValidUser(), mockNotificationSerivce.Object);
            documentWorkflowProcess.AssignActiveReviewer(It.IsAny<int>());

            Assert.IsTrue(methodWasCalled);
        }
    }
}
