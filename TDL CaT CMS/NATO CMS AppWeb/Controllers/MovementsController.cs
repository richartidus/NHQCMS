using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using Nato.Cms.App.Web.Filters;
using System.Net;

namespace Nato.Cms.App.Web.Controllers
{
    [RequireSuperUser]
    public class MovementsController : Controller
    {
        private readonly RepositoryFacade _repositoryFacade = default (RepositoryFacade);

        /// <summary>
        /// constructor
        /// </summary>
        /// <param name="repositoryFacade"></param>
        public MovementsController(RepositoryFacade repositoryFacade)
        {
            _repositoryFacade = repositoryFacade;
        }
     
        #region Movement History
        [HttpGet]
        [GroupSideBar("docId", GroupSource.DocumentFileId)]
        public ActionResult UpdateMovementHistory(int docId)
        {
            ChangeProposal doc = _repositoryFacade.ChangeProposalRepository.Get().First(cp=>cp.DocFileId.Equals(docId));
            Meeting currentMeeting = _repositoryFacade.MeetingRepository.Get().First(m => DateTime.Compare(m.End,DateTime.UtcNow)>=0);
            MovementHistoryViewModel viewModel = new MovementHistoryViewModel
            {
                Movements=_repositoryFacade.MovementRepository.Get().ToList(),
                RecentMeetingNumbers = _repositoryFacade.MeetingRepository.Get().Where(m=>(currentMeeting.Id-2)<=m.Id && m.Id<currentMeeting.Id).ToList(),
                DocumentId=doc.DocFile.Id,
                DocumentName = doc.DocFile.Name,
                MovedTime = DateTime.UtcNow,
                MeetingNumber=currentMeeting.Number,
                ChangePropId =doc.Id,
                MovementId=_repositoryFacade.MovementHistoryRepository.Get().Last(mh => mh.ChangePropId.Equals(doc.Id)).MovementId,
            };
            viewModel.RecentMeetingNumbers.Add(currentMeeting);
            viewModel.MeetingId = currentMeeting.Id;
            return View("ChangeMovement",viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [GroupSideBar("DocumentId", GroupSource.DocumentFileId)]
        public ActionResult UpdateMovementHistory(MovementHistoryViewModel model)
        {
            ActionResult view = View("ChangeMovement",model);

            if (ModelState.IsValid)
            {
                try
                {
                    MovementHistory history = ConvertToMovementHistory(model);
                    history.Movemnt = _repositoryFacade.MovementRepository.Get(history.MovementId);
                    history.ChangeProp = _repositoryFacade.ChangeProposalRepository.Get(history.ChangePropId);
                    
                    _repositoryFacade.MovementHistoryRepository.Save(history);

                    view = RedirectToAction("Document", "Documents", new { docId = model.DocumentId });
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            
            return view;
        }    
           
        private static MovementHistory ConvertToMovementHistory(MovementHistoryViewModel movehist)
        {
            MovementHistory history = new MovementHistory(movehist.ChangePropId, movehist.MovementId, movehist.MeetingId);
            history.ChangeTime(movehist.MovedTime);

            return history;
        }
        #endregion
    }
}