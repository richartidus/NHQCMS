using System;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.ComponentModel;

namespace Nato.Cms.App.Web.Models
{
    public class MovementHistoryViewModel
    {
        [DisplayName("Movement")]
        public string MovementName { get; set; }

        [DisplayName("Meeting")]
        public int MeetingNumber { get; set; }

        public DateTime MovedTime { get; set; }

        public int ChangePropId { get; set; }

        public int MovementId { get; set; }

        public int MeetingId { get;set; }

        public List<Meeting> RecentMeetingNumbers { get; set; }

        public List<Movement> Movements { get; set; }

        public string DocumentName { get; set; }

        public int DocumentId { get; set; }
    }
}