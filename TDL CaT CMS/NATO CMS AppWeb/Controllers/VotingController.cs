using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Linq;
using Nato.Cms.App.Web.Filters;
using System;

namespace Nato.Cms.App.Web.Controllers
{
    public class VotingController : Controller
    {
        private readonly RepositoryFacade _repositoryFacade = default(RepositoryFacade);

        public VotingController(RepositoryFacade repositoryFacade)
        {
            _repositoryFacade = repositoryFacade;
        }

        public ActionResult Index(int groupId)
        {
            Group group = _repositoryFacade.GroupRepository.Get(groupId);
            VotingIndexViewModel model = new VotingIndexViewModel
            {
                GroupId = group.Id,
                GroupName = group.Name,
            };

            return View(model);
        }

        public ActionResult VotingPeriodsIndex(int groupId)
        {
            Group group = _repositoryFacade.GroupRepository.Get(groupId);

            VotingPeriodIndexViewModel model = new VotingPeriodIndexViewModel
            {
                GroupName = group.Name,
                Meetings = _repositoryFacade.MeetingRepository.Get(group).OrderByDescending(m => m.Id).ToList(),
            };

            return View(model);
        }

        public ActionResult VotingPeriodDocumentsIndex(int groupId)
        {
            Group group = _repositoryFacade.GroupRepository.Get(groupId);

            VotingPeriodIndexViewModel model = new VotingPeriodIndexViewModel
            {
                GroupName = group.Name,
                Meetings = _repositoryFacade.MeetingRepository.Get(group).OrderByDescending(m => m.Id).ToList(),
            };

            return View(model);
        }

        #region Getters
        [HttpGet]
        [RequireSuperUser]
        public ActionResult NewVotingPeriod(int groupId)
        {
            Group group = _repositoryFacade.GroupRepository.Get(groupId);
            List<MeetingViewModel> meetings = _repositoryFacade.MeetingRepository.Get(group).Where(m => m.End > DateTime.UtcNow).Select(ConvertToMeetingViewModel).ToList();

            VotingPeriodViewModel model = new VotingPeriodViewModel { Meetings = meetings,StartDate=DateTime.UtcNow,EndDate=DateTime.UtcNow.AddDays(1) };

            return View(model);
        }

        [HttpGet]
        [RequireSuperUser]
        public ActionResult EditPeriod(int periodId)
        {
            VotingPeriodViewModel model = ConvertToVotingPeriodViewModel(_repositoryFacade.VotingRepository.Get(periodId));

            return View(model);
        }
        #endregion

        #region PostBacks
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult NewVotingPeriod([Bind(Exclude = "Id")]VotingPeriodViewModel model)
        {
            ActionResult result = View(model);

            VerifyRestraints(model);

            if (ModelState.IsValid)
            {
                VotingPeriod period = ConvertToVotingPeriodDomainModel(model);
                _repositoryFacade.VotingRepository.Save(period);

                result = RedirectToAction("Index", new { groupId = model.Meetings.First().GroupId });
            }

            return result;
        }

        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult EditPeriod(VotingPeriodViewModel model)
        {
            ActionResult view = View(model);

            VerifyRestraints(model);

            if (ModelState.IsValid)
            {
                VotingPeriod updates = ConvertToVotingPeriodDomainModel(model);
                VotingPeriod period = _repositoryFacade.VotingRepository.Get(updates.Id);
                period.ChangePeriodStart(updates.PeriodStart);
                period.ChangePeriodEnd(updates.PeriodEnd);
                _repositoryFacade.VotingRepository.Save(period);

                view = RedirectToAction("Index", new { groupId = period.Meeting.GroupId });
            }

            return view;
        }

        [HttpPost]
        [RequireSuperUser]
        public ActionResult ChangeStatus(int periodId, bool docs)
        {
            VotingPeriod period = _repositoryFacade.VotingRepository.Get(periodId);

            if (period.Active)
                period.CloseVotingPeriod();
            else 
                period.ActivatePeriod();
            _repositoryFacade.VotingRepository.Save(period);

            var result = docs ? DocumentsByVotingPeriodByMeeting(period.MeetingId) : VotingPeriodByMeeting(period.MeetingId);

            return result;
        }

        [HttpPost]
        public PartialViewResult VotingPeriodByMeeting(int meetingId)
        {
            List<VotingPeriodViewModel> votingPeriods = _repositoryFacade.VotingRepository.Get().Where(v => v.MeetingId.Equals(meetingId)).Select(ConvertToVotingPeriodViewModel).ToList();

            return PartialView("DisplayTemplates/_VotingPeriodDetailsPartialView", votingPeriods);
        }

        [HttpPost]
        public PartialViewResult DocumentsByVotingPeriodByMeeting(int meetingId)
        {
            List<VotingPeriod> votingPeriods = _repositoryFacade.VotingRepository.Get().Where(v => v.MeetingId.Equals(meetingId)).ToList();
            List<VotingPeriodDocumentsViewModel> periodDocuments = new List<VotingPeriodDocumentsViewModel>();
            foreach (VotingPeriod period in votingPeriods)
            {
                List<DocumentVotingLink> documents = _repositoryFacade.DocumentVotingLinkRepository.Get().Where(d => d.VotingPeriodId.Equals(period.Id)).ToList();
                periodDocuments.Add(new VotingPeriodDocumentsViewModel { documents = documents, VotingPeriod = ConvertToVotingPeriodViewModel(period) });
            }

            return PartialView("DisplayTemplates/_VotingPeriodDocumentsPartialView", periodDocuments);
        }
        #endregion
        #region Converters
        private VotingPeriodViewModel ConvertToVotingPeriodViewModel(VotingPeriod votePeriod)
        {

            VotingPeriodViewModel model = new VotingPeriodViewModel
            {
                StartDate = votePeriod.PeriodStart,
                EndDate = votePeriod.PeriodEnd,
                Status = votePeriod.Active ? "Active" : "Closed",
                Id = votePeriod.Id,
                MeetingId = votePeriod.MeetingId,
            };

            return model;
        }

        private VotingPeriod ConvertToVotingPeriodDomainModel(VotingPeriodViewModel model)
        {
            return new VotingPeriod(model.StartDate, model.EndDate, model.MeetingId, model.Id)
            {
                Meeting = _repositoryFacade.MeetingRepository.Get(model.MeetingId),
            };
        }

        private MeetingViewModel ConvertToMeetingViewModel(Meeting meeting)
        {
            var viewModel = new MeetingViewModel
            {
                Id = meeting.Id,
                Number = meeting.Number,
                HostId = meeting.HostId,
                HostName = meeting.Host.Name,
                Start = meeting.Start,
                End = meeting.End,
                GroupId = meeting.Group.Id,
                Location = meeting.Location,
                GroupName=meeting.Group.Name
            };

            return viewModel;
        }
        #endregion

        private void VerifyRestraints(VotingPeriodViewModel model)
        {
            
            Meeting meeting = _repositoryFacade.MeetingRepository.Get(model.MeetingId);
            Meeting meeting2 = _repositoryFacade.MeetingRepository.Get(model.MeetingId-1);

            if (model.StartDate < meeting2.End)
                ModelState.AddModelError("","Voting Period cannot start before end of previous meeting");

            if (model.EndDate > meeting.Start)
                ModelState.AddModelError("","Voting Period cannot finish after Meeting begins");

            if (meeting.End < DateTime.UtcNow || meeting.Start < DateTime.UtcNow)
                ModelState.AddModelError("", "Cannot create Voting Periods for meetings that have already started or finished");

            List<VotingPeriod> votingPeriods = _repositoryFacade.VotingRepository.Get().Where(v => v.MeetingId.Equals(meeting.Id) && !v.Id.Equals(model.Id)).ToList();

            foreach (VotingPeriod period in votingPeriods)
            {
                if ((model.EndDate > period.PeriodStart && model.StartDate < period.PeriodStart)|| (model.StartDate < period.PeriodEnd && model.StartDate >= period.PeriodStart))
                    ModelState.AddModelError("", "Voting Periods cannot overlap");
            }
        }
    }
}