using System;

namespace Nato.Cms.Domain.Models.Meetings
{
    public class MeetingAttendee
    {
        public int Id { get; set; }
        public virtual User User { get; set; }
        public virtual Meeting Meeting { get; set; }

        public bool IsFirstMeeting { get; set; }

        public bool IsLastMeeting { get; set; }
    }
}
