using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{

    public class MovementsController : CmsController
    {
        public MovementsController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService) { }
     
      
        [HttpGet]
        [GroupSideBar("id", GroupIdSource.DocumentId)]
        [RequireUserInGroup("id", GroupIdSource.DocumentId, Account.Roles.Manager)]
        public ActionResult UpdateMovementHistory(int id)
        { 
            ChangeProposal changeProposal = GetRepository<ChangeProposal>().Get(id);
            MovementHistoryViewModel viewModel = default (MovementHistoryViewModel);

            var groupId = changeProposal.Revisions.First().Meeting.Group.Id;

            var meetings =
                 new SelectList(GetRepository<Meeting>().Get(m => m.Group.Id == groupId).OrderByDescending(m => m.End),"Id","Number");
            var sections = BuildSectionSelectList();

            if (meetings.Any())
            {
                viewModel = new MovementHistoryViewModel
                {
                    Sections =  sections,
                    ChangeProposalId = changeProposal.Id,
                    ChangeProposalName = changeProposal.DocumentNumber,
                    Meetings = meetings,
                };
            }
            else
            {
               ModelState.AddModelError("","No meetings exists Cannot add movement without meeting");
            }
            return View("ChangeMovement", viewModel);
        }

        /// <summary>
        /// Deletes the movement from the system
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [GroupSideBar("id", GroupIdSource.MovementId)]    
        public ActionResult Delete(int id)
        {
            var viewModel = default(MovementViewModel);
            try
            {
                var movement = GetRepository<Movement>().Get(id);

                viewModel = new MovementViewModel()
                {
                    Id = movement.Id,
                    Date = movement.MovedTime,
                    Meeting = movement.Meeting.Number,
                    Section = movement.Section.Name,
                    ChangeProposalNumber = movement.ChangeProposal.DocumentNumberBase,
                    ChangeProposalId =  movement.ChangeProposal.Id
                };

            }
            catch (EntityNotFoundException)
            {
                ModelState.AddModelError("","No movement found");
            }
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [GroupSideBar("ChangeProposalId", GroupIdSource.DocumentId)]
        [RequireUserInGroup("ChangeProposalId", GroupIdSource.DocumentId, Account.Roles.Manager)]
        public ActionResult Delete(MovementViewModel model)
        {
            var viewResult = default (ActionResult);

            //var viewModel = default(MovementViewModel);
            try
            {     
                var movement = GetRepository<Movement>().Get(model.Id);
                viewResult = RedirectToActionPermanent("Document", "Documents", new {id = movement.ChangeProposal.Id});
                GetRepository<Movement>().Delete(model.Id);

            }           
            catch (Exception)
            {
               ModelState.AddModelError("","Unable to delete movement");
                viewResult = View(model);
            }
            return viewResult;
        }


        private SelectList BuildSectionSelectList()
        {
            var sections = new SelectList(GetRepository<Section>().Get(), "Id", "Name");
            return sections;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [GroupSideBar("ChangeProposalId", GroupIdSource.DocumentId)]
        [RequireUserInGroup("ChangeProposalId", GroupIdSource.DocumentId, Account.Roles.Manager)]
        public ActionResult UpdateMovementHistory(MovementHistoryViewModel model)
        {
            ActionResult view = View("ChangeMovement",model);

            ChangeProposal changeProposal = GetRepository<ChangeProposal>().Get(model.ChangeProposalId);
            var groupId = changeProposal.Revisions.First().Meeting.Group.Id;

            model.Sections = BuildSectionSelectList();
            model.Meetings = 
                 new SelectList(GetRepository<Meeting>().Get(m => m.Group.Id == groupId).OrderByDescending(m => m.End),"Id","Number");

            // Set the date and time of the Movement Record.
            model.MovedTime = DateTime.Now;

            if (ModelState.IsValid)
            {
                try
                {
                    Movement history = ConvertToMovementHistory(model);
                    history.Section = GetRepository<Section>().Get(history.Section.Id);
                    history.ChangeProposal = GetRepository<ChangeProposal>().Get(history.ChangeProposal.Id);
                    
                    GetRepository<Movement>().Save(history);

                    view = RedirectToAction("Document", "Documents", new {id = model.ChangeProposalId });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            
            return view;
        }
                     
        private Movement ConvertToMovementHistory(MovementHistoryViewModel movehist)
        {
            var changeProposal = GetRepository<ChangeProposal>().Get(movehist.ChangeProposalId);
            var section = GetRepository<Section>().Get(movehist.MovementId);
            var meeting = GetRepository<Meeting>().Get(movehist.MeetingId);

            Movement history = new Movement(changeProposal, section, meeting);
            history.MovedTime = movehist.MovedTime;

            return history;
        }

    }
}