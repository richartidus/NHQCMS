using System;
using System.Linq;
using System.Web.Mvc;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Migrations;
using Nato.Cms.Domain.Repositories;

using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{

    public class MovementsController : CmsController
    {
        

        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="unitOfWork"></param>
        public MovementsController(UnitOfWork unitOfWork):base(unitOfWork)
        {
           
        }
     
      
        [HttpGet]
        [GroupSideBar("id", GroupSource.DocumentFileId)]
        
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
                    MovedTime = DateTime.UtcNow,                    
                    Meetings = meetings,
                  
                };
            }
            else
            {
               ModelState.AddModelError("","No meetings exists Cannot add movement without meeting");
            }
            return View("ChangeMovement", viewModel);
        }

        private SelectList BuildSectionSelectList()
        {
            var sections = new SelectList(GetRepository<Section>().Get(), "Id", "Name");
            return sections;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [GroupSideBar("DocumentId", GroupSource.DocumentFileId)]
        public ActionResult UpdateMovementHistory(MovementHistoryViewModel model)
        {
            ActionResult view = View("ChangeMovement",model);

            ChangeProposal changeProposal = GetRepository<ChangeProposal>().Get(model.ChangeProposalId);
            var groupId = changeProposal.Revisions.First().Meeting.Group.Id;

            model.Sections = BuildSectionSelectList();
            model.Meetings = 
                 new SelectList(GetRepository<Meeting>().Get(m => m.Group.Id == groupId).OrderByDescending(m => m.End),"Id","Number");
 

            if (ModelState.IsValid)
            {
                try
                {
                    Movement history = ConvertToMovementHistory(model);
                    history.Section = GetRepository<Section>().Get(history.SectionId);
                    history.ChangeProposal = GetRepository<ChangeProposal>().Get(history.ChangeProposalId);
                    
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
                     
        private static Movement ConvertToMovementHistory(MovementHistoryViewModel movehist)
        {
            Movement history = new Movement(movehist.ChangeProposalId, movehist.MovementId, movehist.MeetingId);
            history.ChangeTime(movehist.MovedTime);

            return history;
        }

    }
}