using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Converters;
using Nato.Cms.Common.Logging;
using Nato.Cms.Common.Mail;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.UrlService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.DGWMWorkflow;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for working with the document review workflow for DGWM
    /// </summary>
    public class DocumentReviewController : CmsController
    {
        /// <summary>
        /// Mail handler for sending email throughout the document review workflow
        /// </summary>
        private IMailHandler _mMailHandler;

        /// <summary>
        /// Create a new instance of the DocumentReviewWorkflow controller.
        /// </summary>
        /// <param name="logger">Service to write log messages with</param>
        /// <param name="unitOfWork">Primary controller repository</param>
        /// <param name="membershipService">Membership service to use for working with APS.NET users</param>
        /// <param name="profileService">Membership service to use for wortking with ASP.Net profiles</param>
        /// <param name="mailHandler">Service to use for sending emails</param>
        /// <param name="notificationService">Service to use for creating notifications</param>
        public DocumentReviewController(ILogger logger, UnitOfWork unitOfWork,
            IMembershipService membershipService,
            IProfileService profileService, IMailHandler mailHandler,
            INotificationService notificationService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
            _mMailHandler = mailHandler;
        }

        /// <summary>
        /// Return the Manage view for managing a document's workflow process
        /// </summary>
        /// <param name="id">Id of the workflow process to view</param>
        /// <returns>Manage view for managing a workflow process</returns>
        [HttpGet]
        public ActionResult Manage(int id)
        {
            ActionResult returnResult;
            var workflowRepo = GetRepository<DgwmWorkflow>();
            try
            {
                var workflow = workflowRepo.Get(id);
                var workflowProcess = new DgwmWorkflowProcess(workflow);
                var viewModelConverter = new DgwmWorkflowProcessConverter();
                var viewModel = viewModelConverter.ToViewModel(workflowProcess);
                returnResult = View(viewModel);
            }
            catch (EntityNotFoundException)
            {
                ViewBag["Title"] = "Error";
                ViewBag["ErrorMessage"] = "Error occured retrieving document.";
                returnResult = View("ErrorAlert");
            }

            return returnResult;
        }

        /// <summary>
        /// Start the review process, and return a view containing the current review process
        /// </summary>
        /// <param name="id">Id of the document to start a review process for</param>
        /// <returns>View containing the current review process</returns>
        [HttpGet]
        public ActionResult Start(int id)
        {
            var document = GetRepository<ImsDocument>().Get(id);
            var newWorkflow = new DgwmWorkflowProcess(document);
            GetRepository<DgwmWorkflow>().Save(newWorkflow.Workflow);
            return RedirectToAction("Manage", new {id = newWorkflow.Workflow.Id});
        }
    }
}