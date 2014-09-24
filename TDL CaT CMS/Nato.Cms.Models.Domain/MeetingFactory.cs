using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Responsible for building a meeting
    /// </summary>
    public class MeetingFactory
    {

        private IEnumerable<Meeting> m_existingMeetings { get; set; }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="existingMeetings">Set of existing meetings this factory will use</param>
        public MeetingFactory(IEnumerable<Meeting> existingMeetings)
        {
            m_existingMeetings = existingMeetings;

        }


        /// <summary>
        /// Creates a meeting using the supplied parameters
        /// </summary>
        /// <param name="existingMeetings">Collection of existing meetings</param>
        /// <returns>New meeting</returns>
        public Meeting Create(int number, DateTime start, DateTime end, Group group)
        {
            CheckForOpenMeetingPeriodProposedDatesClash(start, end);
            CheckForStoredMeetingsProposedDatesClash(start, end);

            return new Meeting(number, start, end, group);
        }

        /// <summary>
        /// Check that 
        /// </summary>
        /// <param name="start">Start date of proposed meeting</param>
        /// <param name="end">End date of proposed meeting</param>
        private void CheckForStoredMeetingsProposedDatesClash(DateTime start, DateTime end)
        {
           
            if (IsDateDuringExistingMeeting(start))
                throw new ArgumentException("The proposed start date falls within the dates of an existing meeting", "start");

            if (IsDateDuringExistingMeeting(end))
                throw new ArgumentException("The proposed end date falls within the dates of an existing meeting", "end");
        }

        /// <summary>
        /// Determines if supplied date occurs during an existing meeting
        /// </summary>
        /// <param name="date">Date to conduct check on</param>
        /// <returns>Result of check</returns>
        private bool IsDateDuringExistingMeeting(DateTime date)
        {
            var dateClashes = m_existingMeetings.Where(meeting => meeting.Start <= date && meeting.End >= date);
            return dateClashes.Count() > 0;
        }


        /// <summary>
        /// Determines if the proposed meeting dates fall within the currently active meeting period
        /// </summary>
        /// <param name="start">Start of proposed meeting</param>
        /// <param name="end">End of proposed meeting</param>
        /// <exception cref="ArugmentException">Thrown if the proposed dates fall within the active meeting</exception>
        private void CheckForOpenMeetingPeriodProposedDatesClash(DateTime start, DateTime end)
        {

            var lastMeeting = GetLastMeeting();
            var nextMeeting = GetNextMeeting();

            if (lastMeeting != default(Meeting) && nextMeeting != default(Meeting))
            {
                if (lastMeeting.End <= start && start <= nextMeeting.End)
                    throw new ArgumentException("The proposed start date is during the currently open meeting period", "start");
                else if (lastMeeting.End <= end && end <= nextMeeting.End)
                    throw new ArgumentException("The proposed end date is during the currently open meeting period", "end");
            }

        }


        /// <summary>
        /// Gets the next meeting from 
        /// </summary>
        /// <returns>Next Meeting</returns>
        private Meeting GetNextMeeting()
        {
            var nextMeeting = m_existingMeetings.Where(meeting => meeting.Start > DateTime.Now.Date)
                .OrderBy(meeting => meeting.Start)
                .FirstOrDefault();
            return nextMeeting;
        }

        /// <summary>
        /// Get last meeting 
        /// </summary>
        /// <returns>Last Meeting</returns>
        private Meeting GetLastMeeting()
        {
            var lastMeeting = m_existingMeetings.Where(meeting => meeting.End < DateTime.Now.Date)
                .OrderByDescending(meeting => meeting.Start)
                .FirstOrDefault();
            return lastMeeting;
        }

    }
}
