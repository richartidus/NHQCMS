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

        [HttpGet]
        [RequireSuperUser]
        public ActionResult NewVotingPeriod(int groupId)
        {
            Group group = _repositoryFacade.GroupRepository.Get(groupId);
            List<MeetingViewModel> meetings = _repositoryFacade.MeetingRepository.Get(group).Where(m => m.End > DateTime.UtcNow).Select(ConvertToMeetingViewModel).ToList();

            VotingPeriodViewModel model = new VotingPeriodViewModel { Meetings = meetings,StartDate=DateTime.UtcNow,EndDate=DateTime.UtcNow.AddDays(1) };

            return View(model);
        }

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

        private VotingPeriodViewModel ConvertToVotingPeriodViewModel(VotingPeriod votePeriod)
        {

            VotingPeriodViewModel model = new VotingPeriodViewModel
            {
                StartDate = votePeriod.PeriodStart,
                EndDate = votePeriod.PeriodEnd,
                Status = votePeriod.Active ? "Active" : "Closed",
            };

            return model;
        }

        private VotingPeriod ConvertToVotingPeriodDomainModel(VotingPeriodViewModel model)
        {
            return new VotingPeriod(model.StartDate, model.EndDate, model.MeetingId);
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
        }
    }
}