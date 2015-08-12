using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for handling requests for document collaboration
    /// </summary>
    public class CollaborationController : CmsController
    {
        /// <summary>
        /// Document service the controller will use
        /// </summary>
        private DocumentsService DocumentsService { get; set; }
            
        /// <summary>
        /// Returns view for starting a collaboration phase for the document
        /// </summary>
        /// <param name="id">Id of the document</param>
        /// <returns>View for starting collaboration</returns>
        [HttpGet]
        public ActionResult Start(int id)
        {
            var viewModel = new StartCollaborationViewModel()
            {
                DocumentId = id,
                EndDate = DateTime.UtcNow.Date
            };
            return PartialView("_StartCollaborationModal",viewModel);
        }

        /// <summary>
        /// Starts a collaboration phase using the data returned in the model.
        /// </summary>
        /// <param name="model">Model being returned to the controller</param>
        /// <returns>Result of the start collaboration action</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Start(StartCollaborationViewModel model)
        {
            ActionResult returnAction = PartialView("_StartCollaborationModalBody",model);

            if (ModelState.IsValid)
            {                
                var document = GetRepository<Document>().Get(model.DocumentId);

                if (document.GetUnpublishedRevision() != null)
                {
                    DocumentsService.StartCollaboration(model.EndDate, document.GetUnpublishedRevision());
                    returnAction = Json(new {success = true});
                }
                else
                {
                    ModelState.AddModelError(string.Empty,"Document does not have a draft revision.  Cannot start collaboration");
                }

            }
          
            return returnAction;
        }

        /// <summary>
        /// Manual closing of document collaboration phase
        /// </summary>
        /// <param name="id">Id of document to stop collaboration on</param>
        /// <returns>Result of the stop collaboration action</returns>
        [HttpGet]
        [ValidateAntiForgeryToken]
        public ActionResult Stop(int id)
        {
            throw new NotImplementedException();
        }


        /// <summary>
        /// Standard constructor
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Primary controller repository</param>
        /// <param name="membershipService">Membership service to use for working with ASP.NET users.</param>
        /// <param name="profileService">Membership service to use for working with ASP.NET profiles.</param>
        public CollaborationController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService,
            IProfileService profileService) : base(logger, unitOfWork, membershipService, profileService)
        {
            DocumentsService = new DocumentsService(unitOfWork);
        }

        
    }
}