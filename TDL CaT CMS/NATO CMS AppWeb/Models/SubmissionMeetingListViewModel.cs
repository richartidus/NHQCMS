using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models
{
    public class SubmissionMeetingListViewModel
    {
        private IEnumerable<MeetingViewModel> m_meetings = new List<MeetingViewModel>();

        public string Group { get; set; }

        public IEnumerable<MeetingViewModel> Meetings
        {
            get { return m_meetings; }
            set { m_meetings = value; }
        }
    }
}
