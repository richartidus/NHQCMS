using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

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

        public IEnumerable<MeetingActionItemStatusListViewModel> ActionItems { get; set; }

        public Meeting MeetingBeingViewed { get; set; }
    }
}