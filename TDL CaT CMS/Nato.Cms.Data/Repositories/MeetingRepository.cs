using System;
using Nato.Cms.Models.Domain;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Nato.Cms.Data.Repositories
{
    /// <summary>
    /// Meeting repository 
    /// </summary>
    public class MeetingRepository:EntityFrameworkRepositoryBase<Meeting,int>,IMeetingRepository
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="context">Context</param>
        public MeetingRepository(CmsDbContext context) : base(context) { }

        /// <summary>
        /// Returns the meetings for a given group
        /// </summary>
        /// <param name="groupId">Id of groupr</param>
        /// <returns>Meetings for group</returns>
        public IEnumerable<Meeting> Get(Group group)
        {
            var allMeetings = this.Get();
            var meetingsForGroup = allMeetings.Where(meeting => meeting.Group.Equals(group));
            return meetingsForGroup;
        }

        /// <summary>
        /// Saves the meeting in the database
        /// </summary>
        /// <param name="meeting">Meeting to save</param>
        /// <exception cref="ArgumentException">Thrown if meeting fails date range validation</exception>
        public override void Save(Meeting meeting)
        {
            var existingMeetingsForGroup = this.Get(meeting.Group);
            var meetingValidatior = new MeetingDateValidator(existingMeetingsForGroup);
            meetingValidatior.Validate(meeting);
                      
            base.Save(meeting);
        }

        /// <summary>
        /// Gets the current meeting for the passed group.
        /// </summary>
        /// <param name="group">The group to get the meeting for.</param>
        /// <returns>The current meeting for the group if there is one, null otherwise.</returns>
        public Meeting GetCurrentMeetingForGroup(Group group)
        {
            var currentDate = DateTime.Now;

            var currentMeeting = Get(meeting =>
                    meeting.Group.Id == group.Id
                    && meeting.End > currentDate)
                .OrderBy(meeting => meeting.End)
                .FirstOrDefault();

            return currentMeeting;
        }

        /// <summary>
        /// Gets the current meeting for the passed group.
        /// </summary>
        /// <param name="group">The group to get the meeting for.</param>
        /// <returns>The current meeting for the group if there is one, null otherwise.</returns>
        public Meeting GetCurrentMeetingForGroup(Group group)
        {
            var currentDate = DateTime.Now;

            var currentMeeting = Get(meeting =>
                    meeting.Group.Id == group.Id
                    && meeting.End > currentDate)
                .OrderBy(meeting => meeting.End)
                .FirstOrDefault();

            return currentMeeting;
        }

    }
}
