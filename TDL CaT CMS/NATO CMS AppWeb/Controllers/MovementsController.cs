using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    [RequireSuperUser]
    public class MovementsController : Controller
    {
        private readonly RepositoryFacade _repositoryFacade;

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
            
            ////ChangeProposal doc = _repositoryFacade.DocumentRepository.Get<ChangeProposal>().First(cp=>cp.Id.Equals(docId));
            //Revision doc = _repositoryFacade.RevisionRepository.Get(docId);

            //Meeting currentMeeting = _repositoryFacade.MeetingRepository.Get().First(m => DateTime.Compare(m.End,DateTime.UtcNow)>=0);
            //MovementHistoryViewModel viewModel = new MovementHistoryViewModel
            //{
            //    Movements=_repositoryFacade.MovementRepository.Get().ToList(),
            //    RecentMeetingNumbers = _repositoryFacade.MeetingRepository.Get().Where(m=>(currentMeeting.Id-2)<=m.Id && m.Id<currentMeeting.Id).ToList(),
            //    DocumentId=doc.Id,
            //    DocumentName = doc.File.Name,
            //    MovedTime = DateTime.UtcNow,
            //    MeetingNumber=currentMeeting.Number,
            //    MovementId=_repositoryFacade.MovementHistoryRepository.Get().Last(mh => mh.ChangePropId.Equals(doc.DocumentId)).MovementId,
            //};
            //viewModel.RecentMeetingNumbers.Add(currentMeeting);
            //viewModel.MeetingId = currentMeeting.Id;
            //return View("ChangeMovement",viewModel);
            throw new NotImplementedException();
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
                    history.ChangeProp = _repositoryFacade.DocumentRepository.Get<ChangeProposal>(history.ChangePropId);
                    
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