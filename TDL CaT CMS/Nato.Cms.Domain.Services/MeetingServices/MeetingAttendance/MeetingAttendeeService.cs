using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Models.Meetings;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.MeetingServices.Interface;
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
        /// Service for interacting with <see cref="Meeting"/> entities.
        /// </summary>
        private readonly IMeetingService _meetingService;

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingAttendeeService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The unit of work for interacting with database entities.</param>
        /// <param name="meetingService">Service for interacting with <see cref="Meeting"/> entities.</param>
        public MeetingAttendeeService(UnitOfWork unitOfWork, IMeetingService meetingService)
            : base(unitOfWork)
        {
            _meetingService = meetingService
                ?? throw new ArgumentNullException(nameof(meetingService), "Cannot be null.");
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
        /// Deletes a <see cref="MeetingAttendee"/> by the given <see cref="MeetingAttendee"/>.
        /// </summary>
        /// <param name="attendee">The <see cref="MeetingAttendee"/> to delete.</param>
        public void Delete(MeetingAttendee attendee)
        {
            Repository.Delete(attendee.Id);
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
            ValidateUserIsInGroup(attendee.User, attendee.Meeting.Group);
            if (attendee.Meeting.Attendees.Any(m => m.User.Id == attendee.User.Id) == false)
            {
                Save(attendee);
            }
        }

        /// <summary>
        /// Sets the attendance status to Not Attending.
        /// </summary>
        /// <param name="attendee">The attendee's status to change.</param>
        public void SetNotAttending(MeetingAttendee attendee)
        {
            Delete(GetAttendeeId(attendee.User, attendee.Meeting));
        }

        private int GetAttendeeId(User user, Meeting meeting)
        {
            return GetAll()
                .Where(m => m.User.Id == user.Id && m.Meeting.Id == meeting.Id)
                .Select(m => m.Id)
                .SingleOrDefault();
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
