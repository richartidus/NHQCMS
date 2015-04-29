using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    public class MovementRecordViewModel
    {
        public int CurrentMeetingId { get; set; }

        public SelectList Meetings { get; set; }

        public string DocumentTitle { get; set; }

        public List<MovementRecordChangeProposalItemViewModel> ChangeProposals { get; set; }

        public List<string> UniqueConfigurationItems { get; set; }
    }
}