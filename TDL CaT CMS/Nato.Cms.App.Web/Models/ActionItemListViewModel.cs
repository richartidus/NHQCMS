using System.Collections.Generic;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.ActionItems;
using Nato.Cms.App.Web.Models.ActionItemStatusList;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    public class ActionItemListViewModel
    {
        public string DocumentTitle { get; set; }

        public SelectList Meetings { get; set; }

        public int? SelectedMeeting { get; set; }

        public IEnumerable<Meeting> MeetingsWithOpenActionItems { get; set; }

        public bool IsHeadOfDelegation { get; set; }

        public string ParticipatingEntity { get; set; }

        public IEnumerable<RecordActionItemStatusViewModel> ActionItems { get; set; }

        public Meeting MeetingBeingViewed { get; set; }
    }
}
