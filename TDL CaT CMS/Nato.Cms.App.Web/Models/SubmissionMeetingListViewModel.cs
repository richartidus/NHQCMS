using System.Collections.Generic;
using Nato.Cms.App.Web.Models.Meetings;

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
