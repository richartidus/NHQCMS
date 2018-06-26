using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.Meetings;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Exceptions;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Interfaces;

namespace Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance
{
    /// <summary>
    /// Service for interacting with <see cref="MeetingAttendee"/> entities.
    /// </summary>
    public class MeetingAttendeeService : BaseDbEntityService<MeetingAttendee>, IMeetingAttendeeService
    {
        /// <summary>
        /// Private member variable to validate.
        /// </summary>
        private MeetingAttendee _attendee;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingAttendeeService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The unit of work for interacting with database entities.</param>
        public MeetingAttendeeService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Deletes a <see cref="MeetingAttendee"/> by the given <see cref="MeetingAttendee"/>.
        /// </summary>
        /// <param name="id">The Id of the <see cref="MeetingAttendee"/> to delete.</param>
        public void Delete(int id)
        {
            Repository.Delete(id);
        }

        /// <summary>
        /// Checks and returns a users attendance status.
        /// </summary>
        /// <param name="user">The user to check.</param>
        /// <param name="meeting">The meeting in the context of the user's attendance.</param>
        /// <returns>A <see cref="MeetingAttendanceStatus"/>.</returns>
        public MeetingAttendanceStatus GetAttendanceStatus(User user, Meeting meeting)
        {
            var returnResult = MeetingAttendanceStatus.Going;
            if (meeting.Attendees.Any(m => m.User.Id == user.Id) == false)
            {
                returnResult = MeetingAttendanceStatus.NotGoing;
            }

            return returnResult;
        }

        /// <summary>
        /// Gets and returns a <see cref="MeetingAttendee"/>.
        /// </summary>
        /// <param name="user">The user to get the <see cref="MeetingAttendee"/> implementation for.</param>
        /// <param name="meeting">The meeting in context of the <see cref="MeetingAttendee"/>.</param>
        /// <returns>A <see cref="MeetingAttendee"/>.</returns>
        public MeetingAttendee GetAttendee(User user, Meeting meeting)
        {
            return GetAll()
                .Where(m => m.Meeting.Id == meeting.Id && m.User.Id == user.Id)
                .Distinct()
                .ToList()
                .SingleOrDefault();
        }

        /// <summary>
        /// Sets the attendance status to Attending.
        /// </summary>
        /// <param name="attendee">The attendee's status to change.</param>
        public void SetAttending(MeetingAttendee attendee)
        {
            _attendee = attendee;
            Validate();
            ValidateUserIsInGroup(_attendee.User, _attendee.Meeting.Group);
            if (attendee.Meeting.Attendees.Any(m => m.User.Id == _attendee.User.Id) == false)
            {
                Save(_attendee);
            }
        }

        /// <summary>
        /// Sets the attendance status to Not Attending.
        /// </summary>
        /// <param name="attendee">The attendee's status to change.</param>
        public void SetNotAttending(MeetingAttendee attendee)
        {
            _attendee = attendee;
            Validate();
            if (attendee.Id == 0)
            {
                _attendee = GetAll()
                    .Where(m => m.Meeting.Id == attendee.Meeting.Id && m.User.Id == attendee.User.Id)
                    .Distinct()
                    .Single();
            }

            Delete(_attendee.Id);
        }

        /// <summary>
        /// Ensures that the <see cref="MeetingAttendee"/> model is in a valid state before saving/deleting.
        /// </summary>
        private void Validate()
        {
            if (_attendee == null)
            {
                throw new ArgumentNullException(nameof(_attendee), "Cannot be null.");
            }
        }

        /// <summary>
        /// Validates that the <see cref="MeetingAttendee"/> is in the <see cref="Group"/>.
        /// </summary>
        /// <param name="user"><see cref="User"/> to validate.</param>
        /// <param name="group"><see cref="Group"/> to validate.</param>
        private void ValidateUserIsInGroup(User user, Group group)
        {
            if (group.IsActive(user) == false)
            {
                throw new UserCannotAttendMeetingException(
                    $@"User '{user.FullName}' with an ID of '{user.Id}' does not have an account with group
                    '{group.FullName}' with an ID of '{group.Id}'");
            }
        }
    }
}
