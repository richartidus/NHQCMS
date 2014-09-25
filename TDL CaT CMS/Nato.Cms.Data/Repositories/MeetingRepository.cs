using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public new IEnumerable<Meeting> Get(Group group)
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
    }
}
