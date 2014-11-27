using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.Web.Mvc;
using System.Linq;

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
                Meetings = _repositoryFacade.MeetingRepository.Get(group).ToList(),
            };

            return View(model);
        }

        public PartialViewResult VotingPeriodByMeeting(int meetingId)
        {
            List<VotingPeriodViewModel> votingPeriods = _repositoryFacade.VotingRepository.Get().Where(v => v.MeetingId.Equals(meetingId)).Select(ConvertToViewModel).ToList();

            return PartialView("~/DisplayTemplates/_VotingPeriodDetailsPartialView", votingPeriods);
        }

        private VotingPeriodViewModel ConvertToViewModel(VotingPeriod votePeriod)
        {

            VotingPeriodViewModel model = new VotingPeriodViewModel
            {
                StartDate = votePeriod.PeriodStart,
                EndDate = votePeriod.PeriodEnd,
                Status = votePeriod.Active ? "Active" : "Closed",
            };

            return model;
        }
    }
}