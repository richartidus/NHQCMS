using System;
using System.Linq;
using Nato.Cms.App.Web.Models.Calendar;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Events;

namespace Nato.Cms.App.Web.Builders.Calendar
{
    /// <summary>
    /// Builder for building a <see cref="ViewMeetingCalendarEventViewModel"/>.
    /// </summary>
    public class ViewMeetingCalendarEventViewModelBuilder
    {
        /// <summary>
        /// <see cref="Meeting"/> used to build the view model with.
        /// </summary>
        private Meeting _meeting;

        /// <summary>
        /// The current <see cref="User"/> to build the view mdoel with
        /// </summary>
        private User _currentUser;

        /// <summary>
        /// A boolean value to determinge if the current <see cref="User"/> is in the event group.
        /// </summary>
        private bool _canViewMeeting;

        /// <summary>
        /// Initializes a new instance of the <see cref="ViewMeetingCalendarEventViewModelBuilder"/> class.
        /// </summary>
        public ViewMeetingCalendarEventViewModelBuilder()
        {
        }

        /// <summary>
        /// Builds a <see cref="ViewMeetingCalendarEventViewModel"/>.
        /// </summary>
        /// <returns>A <see cref="ViewMeetingCalendarEventViewModel"/>.</returns>
        public ViewMeetingCalendarEventViewModel Build()
        {
            Validate();
            SetCanView();
            var calendarEvent = GetCalendarEvent();
            var returnResult = new ViewMeetingCalendarEventViewModel(
                calendarEvent,
                _meeting,
                GetUserAttendanceStatus())
            {
                CanViewMeeting = _canViewMeeting
            };

            return returnResult;
        }

        /// <summary>
        /// Sets the current <see cref="User"/> that will be used to build the view model with.
        /// </summary>
        /// <param name="user">The current <see cref="User"/> to build the view model with.</param>
        /// <returns>This builder.</returns>
        public ViewMeetingCalendarEventViewModelBuilder SetCurrentUser(User user)
        {
            _currentUser = user;
            return this;
        }

        /// <summary>
        /// Sets the <see cref="Meeting"/> that will be used to build the view model with.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> to build the view model with.</param>
        /// <returns>This builder.</returns>
        public ViewMeetingCalendarEventViewModelBuilder SetMeeting(Meeting meeting)
        {
            _meeting = meeting;
            return this;
        }

        /// <summary>
        /// Method for setting the attendance status of the <see cref="User"/>.
        /// </summary>
        /// <returns>This builder.</returns>
        private MeetingAttendanceStatus GetUserAttendanceStatus()
        {
            var meetingAttendanceStatus = MeetingAttendanceStatus.NotGoing;

            if (_meeting.Attendees.Select(x => x.User).Contains(_currentUser))
            {
                meetingAttendanceStatus = MeetingAttendanceStatus.Going;
            }

            return meetingAttendanceStatus;
        }

        /// <summary>
        /// Method for getting a <see cref="MeetingCalendarEvent"/>.
        /// </summary>
        /// <returns>A <see cref="MeetingCalendarEvent"/>.</returns>
        private MeetingCalendarEvent GetCalendarEvent()
        {
            return new MeetingCalendarEvent(_meeting);
        }

        /// <summary>
        /// Method for determining if a <see cref="User"/> can view a <see cref="Meeting"/>.
        /// </summary>
        /// <returns>This builder.</returns>
        private ViewMeetingCalendarEventViewModelBuilder SetCanView()
        {
            if (_meeting.Group.Accounts.Select(x => x.User).Contains(_currentUser))
            {
                _canViewMeeting = true;
            }
            else
            {
                _canViewMeeting = false;
            }

            return this;
        }

        /// <summary>
        /// Validates all of the member variables to ensure that we have all the data necessary to build the view model.
        /// </summary>
        private void Validate()
        {
            if (_meeting == null)
            {
                throw new ArgumentNullException(nameof(SetMeeting), "Not called.");
            }

            if (_currentUser == null)
            {
                throw new ArgumentNullException(nameof(SetCurrentUser), "Not called.");
            }
        }
    }
}