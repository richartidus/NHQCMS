using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Meetings;

namespace Nato.Cms.App.Web.Builders
{
    /// <summary>
    /// Builder for building a <see cref="MeetingAttendee"/>.
    /// </summary>
    public class MeetingAttendeeDomainModelBuilder
    {
        /// <summary>
        /// The meeting to build a domain model with.
        /// </summary>
        private Meeting _meeting;

        /// <summary>
        /// The user to build a domain model with.
        /// </summary>
        private User _user;

        /// <summary>
        /// Indicates if this is the <see cref="User"/>s first meeting.
        /// </summary>
        private bool _isFirstMeeting;

        /// <summary>
        /// Indicates if this is the users last meeting.
        /// </summary>
        private bool _isLastMeeting;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingAttendeeDomainModelBuilder"/> class.
        /// </summary>
        public MeetingAttendeeDomainModelBuilder()
        {
        }

        /// <summary>
        /// Sets the <see cref="MeetingAttendee"/> status of whether this is the users first or last meeting.
        /// </summary>
        /// <param name="isFirstMeeting">A boolean variable indicating if this is the users first meeting.</param>
        /// <returns>This builder.</returns>
        public MeetingAttendeeDomainModelBuilder SetFirstMeeting(bool isFirstMeeting)
        {
            _isFirstMeeting = isFirstMeeting;

            return this;
        }

        /// <summary>
        /// Method for setting the meeting status.
        /// </summary>
        /// <param name="isLastMeeting">A boolean variable indication if this is the users last meeting.</param>
        /// <returns>This builder.</returns>
        public MeetingAttendeeDomainModelBuilder SetLastMeeting(bool isLastMeeting)
        {
            _isLastMeeting = isLastMeeting;

            return this;
        }

        /// <summary>
        /// Sets the <see cref="Meeting"/> that will be used to build the domain model with.
        /// </summary>
        /// <param name="meeting">The meeting to set.</param>
        /// <returns>This builder.</returns>
        public MeetingAttendeeDomainModelBuilder SetMeeting(Meeting meeting)
        {
            _meeting = meeting
                ?? throw new ArgumentNullException(nameof(meeting), "Cannot be null.");
            return this;
        }

        /// <summary>
        /// Sets the <see cref="User"/> that will be used to build the domain model with.
        /// </summary>
        /// <param name="user">The user to set.</param>
        /// <returns>This builder.</returns>
        public MeetingAttendeeDomainModelBuilder SetUser(User user)
        {
            _user = user
                ?? throw new ArgumentNullException(nameof(user), "Cannot be null.");
            return this;
        }

        /// <summary>
        /// Builds a <see cref="MeetingAttendee"/>.
        /// </summary>
        /// <returns>A <see cref="MeetingAttendee"/>.</returns>
        public MeetingAttendee Build()
        {
            Validate();
            return new MeetingAttendee()
            {
                User = _user,
                Meeting = _meeting,
                IsFirstMeeting = _isFirstMeeting,
                IsLastMeeting = _isLastMeeting
            };
        }

        /// <summary>
        /// Ensures that <see cref="Meeting"/> and <see cref="User"/> is in a valid state.
        /// </summary>
        private void Validate()
        {
            if (_meeting == null)
            {
                throw new BuilderException(
                    $"{nameof(SetMeeting)} not called or set to null.",
                    nameof(SetMeeting));
            }

            if (_user == null)
            {
                throw new BuilderException(
                    $"{nameof(SetUser)} not called or set to null.",
                    nameof(SetUser));
            }
        }
    }
}