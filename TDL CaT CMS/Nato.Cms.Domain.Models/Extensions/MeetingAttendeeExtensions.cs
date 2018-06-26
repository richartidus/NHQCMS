using System;
using Nato.Cms.Domain.Models.Meetings;

namespace Nato.Cms.Domain.Models.Extensions
{
    /// <summary>
    /// Extension methods for the <see cref="MeetingAttendee"/> model.
    /// </summary>
    public static class MeetingAttendeeExtensions
    {
        /// <summary>
        /// Gets the meeting attendance display value for the meeting attendee passed in.
        /// </summary>
        /// <param name="attendee">The attendee to get the display value for.</param>
        /// <returns>The display value for the meeting attendee.</returns>
        public static string MeetingAttendanceDisplayValue(this MeetingAttendee attendee)
        {
            if (attendee == null)
            {
                throw new ArgumentNullException(nameof(attendee), "Attendee cannot be null.");
            }

            var returnString = string.Empty;

            if (attendee.IsFirstMeeting && !attendee.IsLastMeeting)
            {
                returnString = "First meeting";
            }
            else if (!attendee.IsFirstMeeting && attendee.IsLastMeeting)
            {
                returnString = "Last meeting";
            }
            else if (attendee.IsFirstMeeting && attendee.IsLastMeeting)
            {
                returnString = "First and last meeting";
            }

            return returnString;
        }
    }
}
