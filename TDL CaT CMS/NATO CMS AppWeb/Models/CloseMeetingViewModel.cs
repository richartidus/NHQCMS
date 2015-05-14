using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class CloseMeetingViewModel
    {
        public bool AllReportActionsClosed { get; set; }

        public bool ANewMeetingHasBeenOpened { get; set; }

        public Meeting Meeting { get; set; }

        public int MeetingId { get; set; }

        public DateTime EndDate { get; set; }
    }
}