using System;
using System.Collections.Generic;
using System.Linq;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Responsible for validating a meeting against a set of existing meetings
    /// </summary>
    public class MeetingDateValidator
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="existingMeetings">Set of existing meetings this validator will use</param>
        public MeetingDateValidator(IEnumerable<Meeting> existingMeetings)
        {
            m_fullMeetingSet = existingMeetings;
        }

        /// <summary>
        /// The set of meetings to run validation checks against
        /// </summary>
        private IEnumerable<Meeting> m_meetingSetToValidateAgainst { get; set; }

        /// <summary>
        /// The full set of meetings this validator was supplied
        /// </summary>
        private IEnumerable<Meeting> m_fullMeetingSet { get; set; }

        /// <summary>
        /// Validates the dates of the meeting against an existing set of meetings for date clashes
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when the meeting dates are invalid</exception>"
        public void Validate(Meeting meeting)
        {
            if (m_fullMeetingSet.Contains(meeting))
            {
                m_meetingSetToValidateAgainst = m_fullMeetingSet.Where(m => !m.Equals(meeting));
            }
            else
            {
                m_meetingSetToValidateAgainst = m_fullMeetingSet;
            }

            CheckForOpenMeetingPeriodProposedDatesClash(meeting);
            CheckForStoredMeetingsProposedDatesClash(meeting.Start, meeting.End);
            CheckForInnerMeeting(meeting);
        }

        /// <summary>
        /// Checks that the new meeting dates don't surround an existing meeting
        /// </summary>
        /// <param name="meeting"></param>
        private void CheckForInnerMeeting(Meeting meeting)
        {
            var innerMeetings = m_meetingSetToValidateAgainst.Where
                (
                    m =>
                        meeting.Start <= m.Start && meeting.End >= m.End
                );

            if (innerMeetings.Count() > 0)
            {
                throw new ArgumentException("Proposed meeting dates surround another meeting");
            }
        }

        /// <summary>
        /// Check that 
        /// </summary>
        /// <param name="start">Start date of proposed meeting</param>
        /// <param name="end">End date of proposed meeting</param>
        private void CheckForStoredMeetingsProposedDatesClash(DateTime start, DateTime end)
        {
            if (IsDateDuringExistingMeeting(start))
            {
                throw new ArgumentException(
                    "The proposed start date falls within the dates of an existing meeting", 
                    "start");
            }

            if (IsDateDuringExistingMeeting(end))
            {
                throw new ArgumentException(
                    "The proposed end date falls within the dates of an existing meeting", 
                    "end");
            }
        }

        /// <summary>
        /// Determines if supplied date occurs during an existing meeting
        /// </summary>
        /// <param name="date">Date to conduct check on</param>
        /// <returns>Result of check</returns>
        private bool IsDateDuringExistingMeeting(DateTime date)
        {
            var dateClashes =
                m_meetingSetToValidateAgainst.Where(meeting => meeting.Start <= date && meeting.End >= date);
            return dateClashes.Count() > 0;
        }

        /// <summary>
        /// Determines if the proposed meeting dates fall within the currently active meeting period
        /// </summary>
        /// <param name="start">Start of proposed meeting</param>
        /// <param name="end">End of proposed meeting</param>
        /// <exception cref="ArugmentException">Thrown if the proposed dates fall within the active meeting</exception>
        private void CheckForOpenMeetingPeriodProposedDatesClash(Meeting meeting)
        {
            var lastMeeting = GetLastMeeting();
            var nextMeeting = GetNextMeeting();

            if (!IsEditingOpenMeetingPeriod(meeting))
            {
                // if revalidating a meeting in an open meeting period don't carry out check
                if (lastMeeting != default(Meeting) && nextMeeting != default(Meeting))
                {
                    if (lastMeeting.End <= meeting.Start && meeting.Start <= nextMeeting.End)
                    {
                        throw new ArgumentException(
                            "The proposed start date is during the currently open meeting period", 
                            "start");
                    }
                    else if (lastMeeting.End <= meeting.End && meeting.End <= nextMeeting.End)
                    {
                        throw new ArgumentException(
                            "The proposed end date is during the currently open meeting period", 
                            "end");
                    }
                }
            }
        }

        /// <summary>
        /// Determines whether the meeting being checked is part of the open meeting period
        /// </summary>
        /// <param name="meeting">Meeting being edited</param>
        /// <returns></returns>
        private bool IsEditingOpenMeetingPeriod(Meeting meeting)
        {
            var nextMeeting = m_fullMeetingSet.Where(m => m.Start > DateTime.Now.Date)
                .OrderBy(m => m.Start)
                .FirstOrDefault();

            var lastMeeting = m_fullMeetingSet.Where(m => m.End < DateTime.Now.Date)
                .OrderByDescending(m => m.Start)
                .FirstOrDefault();

            return meeting.Equals(nextMeeting) || meeting.Equals(lastMeeting);
        }

        /// <summary>
        /// Gets the next meeting from 
        /// </summary>
        /// <returns>Next Meeting</returns>
        private Meeting GetNextMeeting()
        {
            var nextMeeting = m_meetingSetToValidateAgainst.Where(meeting => meeting.Start > DateTime.Now.Date)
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
            var lastMeeting = m_meetingSetToValidateAgainst.Where(meeting => meeting.End < DateTime.Now.Date)
                .OrderByDescending(meeting => meeting.Start)
                .FirstOrDefault();
            return lastMeeting;
        }
    }
}
