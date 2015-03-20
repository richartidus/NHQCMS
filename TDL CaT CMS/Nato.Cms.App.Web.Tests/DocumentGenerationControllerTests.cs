using System;
using System.Collections.Generic;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Tests.Mocks;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.MembershipService;
using Nato.Cms.Models.Domain;
using Nato.Cms.SharePoint;

namespace Nato.Cms.App.Web.Tests
{
    [TestClass]
    public class DocumentGenerationControllerTests
    {
        private DocumentGenerationViewModel _model;
        private DocumentGenerationController _controller;
        private UnitOfWork _unitOfWork;
        private IMembershipService _membershipService;
        private IProfileService _profileService;
        private ILogger _logger;
        private Mock<HttpContextBase> _mockHttpContext;

        [TestInitialize]
        public void Initialize()
        {
            Nation nation= new Nation("test",1);
            Group group = new Group(1,"test"){DocumentPrefix = "TEST"};
            _model=new DocumentGenerationViewModel
            {
                Classification = new Classification("test",true,1),
                ConfigNumber = 1,
                Item = new ConfigurationItem(1,"test","ABC",nation),
                Nation = "GBR",
                Meeting = new Meeting(1,DateTime.UtcNow, DateTime.UtcNow.AddDays(5),group),
                Group = group,
                DocRelevancy = "SD",
                DocType = new DocumentType(new List<string> { "Title", "DocNumber", "ConfigItem", "Revisions", "Group", "Classification", "Releasability", "GroupId" },
                    "test", "test", "TR", 1, 1, 1),
                Releasability = new Releasability("test",1),
                Title = "Test",
                DocNumber = "TEST-SD-12-ABC-GBR-M11-R0",
                Dnco = new List<string> { "Group", "-", "Relevancy", "-", "Number", "ConfigurationItem", "-", "Nation", "-", "Meeting", "-", "Revision" }
            };

            _unitOfWork = UnitOfWorkMocker.MockUnitOfWork().Object;
            _profileService = new Mock<IProfileService>().Object;
            _membershipService = UnitOfWorkMocker.MockMembershipService().Object;
            _logger = new Mock<ILogger>().Object;

            var mockCookie = new Cookie()
            {
                Name = "FedAuth",
                Value = "77u/PD94bWwgdmVyc2lvbj0iMS4wIiBlbmNvZGluZz0idXRmLTgiPz48U1A+MCMuZnxleHR8bWFkZGVyc29uajAxLDAjLmZ8ZXh0fG1hZGRlcnNvbmowMSwxMzA2MzYzMTAwNjc2NTAxODAsVHJ1ZSx0NW1RbytsUWRGcHl4RjRBUkRnME9RbWtKbFFEbXFpMnVycTZ5dGt5REp3QmJzL2lWaHRwQXVFSm1TcnR3T0w1YVBrczJ5c2svMDBHUDFldVFWRTVNVU05NHo0bUsyR3orN2ZrQjZRUW9YUkpJN09zdXpSaUs2dlBmVzlydTVGRFpuajRjSzUwN0pEbnkxajAxVHI5a0tBRy83MUVTY2hWdlNvOHVJQ3hkcmxmallERTJiTEJKWUZ0ZkZ0M3JoTlJQNno1dHdkT0t4aE9qNmc3b1NraGxPZm41Q2EyVlJwbXJrNWlJRzBySUZ2RWpEZFZpUFFBWUpNZEMwbDBoTWlBSkF0aUg5OFhqUHQ0Y3BPbTJPRStyWk10em1uZXE2cG1PeUV0d1dNVEY3UmFtaEdZWjB5RC83SFBvalR5cTBtUlBpTWl2SUw3YXRKVjU3ZHkzL1JNY0E9PSxodHRwczovL3Nwc3J2LWJuOjgzL192dGlfYmluL2F1dGhlbnRpY2F0aW9uLmFzbXg8L1NQPg==",
                Domain = "spsrv-bn"
            };
            _mockHttpContext = new Mock<HttpContextBase>();

            _mockHttpContext.Setup(c => c.Session[SharePointHelper.COOKIE_SESSION_VARIABLE]).Returns(mockCookie);
        }

        private void CompleteController()
        {
            _mockHttpContext.Setup(c => c.Session["model"]).Returns(_model);

            _controller = new DocumentGenerationController(_unitOfWork, _membershipService, _profileService, _logger)
            {
                ControllerContext = new ControllerContext(_mockHttpContext.Object, new RouteData(), new Mock<ControllerBase>().Object)
            };
        }

        [TestMethod]
        public void TestValidationFailsMissingClassification()
        {
            _model.Classification = null;

            CompleteController();

            string result = _controller.ValidateDocumentAttributes();

            Assert.AreEqual("Select Classification\r\n",result);
        }

        [TestMethod]
        public void TestValidationFailsMissingTitle()
        {
            _model.Title = null;

            CompleteController();

            string result = _controller.ValidateDocumentAttributes();

            Assert.AreEqual("Enter Title\r\n", result);
        }

        [TestMethod]
        public void TestValidationFailsMissingConfigItem()
        {
            _model.Item = null;

            CompleteController();

            string result = _controller.ValidateDocumentAttributes();

            Assert.AreEqual("Select Configuration Item\r\n", result);
        }

        [TestMethod]
        public void TestValidationFailsMissingReleasability()
        {
            _model.Releasability = null;

            CompleteController();

            string result = _controller.ValidateDocumentAttributes();

            Assert.AreEqual("Select Releasability\r\n", result);
        }

        [TestMethod]
        public void TestValidationFailsMissingRelevancy()
        {
            _model.DocRelevancy = null;

            CompleteController();

            string result = _controller.ValidateDocumentAttributes();

            Assert.AreEqual("Select Document Relevancy\r\n", result);
        }

        [TestMethod]
        public void TestValidationPassesMissingConfigItemWhenNotRelevant()
        {
            _model.Item = null;
            _model.Dnco.Remove("ConfigurationItem");

            CompleteController();

            string result = _controller.ValidateDocumentAttributes();

            Assert.AreEqual("passed Validation", result);
        }

        [TestMethod]
        public void TestValidationPassesMissingRelevancyWhenNotRelevant()
        {
            _model.DocRelevancy = null;
            _model.Dnco.Remove("Relevancy");

            CompleteController();

            string result = _controller.ValidateDocumentAttributes();

            Assert.AreEqual("passed Validation", result);
        }
    }
}
