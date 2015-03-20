using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Domain.Repositories.Extensions
{
    /// <summary>
    /// Extensions to generic repository of type <see cref="Meeting"/>
    /// </summary>
    public static class MeetingRepository
    {

        //var existingMeetingsForGroup = this.Get(meeting.Group);
        //    var meetingValidatior = new MeetingDateValidator(existingMeetingsForGroup);
        //    meetingValidatior.Validate(meeting);
                      
        //    base.Save(meeting);

        public static IEnumerable<Meeting> Get(this GenericRepository<Meeting> repository, Group group)
        {
            var meetingsForGroup = repository.Get(meeting => meeting.Group.Id == group.Id);     
            return meetingsForGroup;
        }

        /// <summary>
        /// Gets the current meeting for the passed group.
        /// </summary>
        /// <param name="group">The group to get the meeting for.</param>
        /// <returns>The current meeting for the group if there is one, null otherwise.</returns>
        public static Meeting GetCurrentMeetingForGroup(this GenericRepository<Meeting> repository, Group group)
        {
            var currentDate = DateTime.Now;

            var currentMeeting = repository.Get(meeting =>
                    meeting.Group.Id == group.Id
                    && meeting.End > currentDate)
                .OrderBy(meeting => meeting.End)
                .FirstOrDefault();

            return currentMeeting;
        }
    }
}
