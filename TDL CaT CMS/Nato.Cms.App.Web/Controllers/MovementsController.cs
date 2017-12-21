using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    public class MovementsController : CmsController
    {
        public MovementsController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        [HttpGet]
        [GroupSideBar("id", ResolverIdSource.DocumentId)]
        [RequireInGroupWithPermission(Permission.ChangeProposalManageMovements, "id", ResolverIdSource.DocumentId)]
        public PartialViewResult UpdateMovementHistory(int id)
        {
            ChangeProposal changeProposal = GetRepository<ChangeProposal>().Get(id);
            MovementHistoryViewModel viewModel = default(MovementHistoryViewModel);

            var group = changeProposal.Revisions.First().Meeting.Group;

            var meetings =
                new SelectList(
                    group.GetAllOpenAndClosedMeetings(),
                    "Id",
                    "Number");
            var sections = BuildSectionSelectList();

            if (meetings.Any())
            {
                viewModel = new MovementHistoryViewModel
                {
                    MeetingId = group.CurrentMeeting.Id,
                    Sections = sections,
                    ChangeProposalId = changeProposal.Id,
                    ChangeProposalName = changeProposal.DocumentNumber,
                    Meetings = meetings,
                };
            }
            else
            {
                ModelState.AddModelError(string.Empty, "No meetings exists Cannot add movement without meeting");
            }

            return PartialView("ChangeMovement", viewModel);
        }

        /// <summary>
        /// Updates the movement history for a Change Proposal.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireInGroupWithPermission(Permission.ChangeProposalManageMovements, "ChangeProposalId", ResolverIdSource.DocumentId)]
        public JsonResult UpdateMovementHistory(MovementHistoryViewModel model)
        {
            var success = true;
            var error = string.Empty;
            try
            {
                model.MovedTime = DateTime.Now;
                Movement history = ConvertToMovementHistory(model);
                history.Section = GetRepository<Section>().Get(history.Section.Id);
                history.ChangeProposal = GetRepository<ChangeProposal>().Get(history.ChangeProposal.Id);
                GetRepository<Movement>().Save(history);
            }
            catch (Exception)
            {
                error = "Your request was not able to be processed at this time.";
                success = false;
            }

            return Json(new { Success = success, Error = error }, JsonRequestBehavior.AllowGet);
        }

        /// <summary>
        /// Deletes the movement from the system
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [GroupSideBar("id", ResolverIdSource.MovementId)]
        [RequireInGroupWithPermission(Permission.ChangeProposalManageMovements, "id", ResolverIdSource.MovementId)]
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
                    ChangeProposalNumber = movement.ChangeProposal.DocumentNumber,
                    ChangeProposalId = movement.ChangeProposal.Id
                };
            }
            catch (EntityNotFoundException)
            {
                ModelState.AddModelError(string.Empty, "No movement found");
            }

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [GroupSideBar("ChangeProposalId", ResolverIdSource.DocumentId)]
        [RequireInGroupWithPermission(Permission.ChangeProposalManageMovements, "ChangeProposalId", ResolverIdSource.DocumentId)]
        public ActionResult Delete(MovementViewModel model)
        {
            var viewResult = default(ActionResult);

            try
            {
                var movement = GetRepository<Movement>().Get(model.Id);
                viewResult = RedirectToActionPermanent("Document", "Documents", new { id = movement.ChangeProposal.Id });
                GetRepository<Movement>().Delete(model.Id);
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Unable to delete movement");
                viewResult = View(model);
            }

            return viewResult;
        }

        private SelectList BuildSectionSelectList()
        {
            var sections = new SelectList(GetRepository<Section>().Get().OrderBy(section => section.MovementOrder), "Id", "Name");
            return sections;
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
