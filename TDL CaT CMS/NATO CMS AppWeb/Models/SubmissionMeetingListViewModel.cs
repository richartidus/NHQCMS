using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class SubmissionMeetingListViewModel
    {
        private IEnumerable<MeetingViewModel> m_meetings = new List<MeetingViewModel>();
        
        public string Group { get; set; }

        private IEnumerable<MeetingViewModel> Meetings
        {
            get { return m_meetings; }
            set { m_meetings = value; }
        }
    }
}