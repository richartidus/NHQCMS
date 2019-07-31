using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Meetings;
using Nato.Cms.Domain.Models.Meetings.Reports;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models
{
    /// <summary>
    /// Represents the physical sit down meeting of a meeting period
    /// </summary>
    public class Meeting : DataStoreEntityBase
    {
        /// <summary>
        /// Member variable for property <see cref="End"/>
        /// </summary>
        private DateTime _endDate = default(DateTime);

        /// <summary>
        /// Member variable for property <see cref="Start"/>
        /// </summary>
        private DateTime _startDate = default(DateTime);

        /// <summary>
        /// Initializes a new instance of the <see cref="Meeting"/> class.
        /// </summary>
        /// <param name="number">The number of the <see cref="Meeting"/>.</param>
        /// <param name="start">The start date for the <see cref="Meeting"/>.</param>
        /// <param name="end">The end date for the <see cref="Meeting"/>.</param>
        /// <param name="group">The group that the <see cref="Meeting"/> has been raised for.</param>
        /// <param name="id">Id of the <see cref="Meeting"/>.</param>
        [SuppressMessage(
            "Microsoft.Usage",
            "CA2214:DoNotCallOverridableMethodsInConstructors",
            Justification = "Supressed warning as property is only virtual due to Entity framework")]
        public Meeting(int number, DateTime start, DateTime end, Group group, int id = default(int))
            : base(id)
        {
            Number = number;
            Group = group;
            ChangesDates(start, end);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Meeting"/> class.
        /// </summary>
        /// <remarks>Constructor for Entity Framework.</remarks>
        protected Meeting()
        {
        }

        /// <summary>
        /// Gets or sets the status used to determine whether a meeting is open, closed or pending.
        /// </summary>
        public MeetingStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="MeetingAttendee"/> entities attending the meeting.
        /// </summary>
        public virtual ICollection<MeetingAttendee> Attendees { get; set; }

        /// <summary>
        /// Gets or sets the old implementation of <see cref="MeetingAttendee"/>s to convert to new model.
        /// </summary>
        /// <remarks>
        /// This property can be deleted after the migration:
        /// AddFirstOrLastMeetingToMeetingAttendees
        /// has been run on the NATO REACH servers.
        /// </remarks>
        [Obsolete("Used for converting old meeting data, use Attendees instead.")]
        public virtual ICollection<User> AttendeesOld { get; set; }

        /// <summary>
        /// Gets or sets the planned start date for the meeting.
        /// </summary>
        /// <remarks>
        /// When getting always returns the start of the day (i.e. 00:00:00).
        /// When setting only stores the date, not the time.
        /// </remarks>
        [DataType(DataType.Date)]
        public DateTime Start
        {
            get
            {
                return _startDate.Date;
            }

            protected set
            {
                if (value == DateTime.MinValue || value == DateTime.MaxValue)
                {
                    throw new ArgumentException(
                        $"{nameof(Start)} cannot be {nameof(DateTime.MinValue)} or {nameof(DateTime.MaxValue)}.",
                        nameof(Start));
                }

                _startDate = value.Date;
            }
        }

        /// <summary>
        /// Gets or sets the planned end date for the meeting.
        /// </summary>
        /// <remarks>
        /// When getting always returns the end of the day (i.e. 23:59:59).
        /// When setting only stores the date, not the time.
        /// </remarks>
        [DataType(DataType.Date)]
        public DateTime End
        {
            get
            {
                return _endDate.Date.AddDays(1).AddSeconds(-1);
            }

            protected set
            {
                if (value == DateTime.MinValue || value == DateTime.MaxValue)
                {
                    throw new ArgumentException(
                        $"{nameof(End)} cannot be {nameof(DateTime.MinValue)} or {nameof(DateTime.MaxValue)}.",
                        nameof(End));
                }

                _endDate = value.Date;
            }
        }

        /// <summary>
        /// Gets or sets the meeting number for the application
        /// </summary>
        public int Number { get; set; }

        /// <summary>
        /// Gets or sets the location of the meeting
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets the database id of the host
        /// </summary>
        public int? HostId { get; set; }

        /// <summary>
        /// Gets or sets the hosts of the meeting
        /// </summary>
        public virtual DocumentOwner Host { get; set; }

        /// <summary>
        /// Gets or sets t he database id of the group
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the group holding the meeting
        /// </summary>
        public virtual Group Group { get; protected set; }

        /// <summary>
        /// Gets or sets the <see cref="Releasability"/> of the meeting.
        /// </summary>
        public virtual Releasability Releasability { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Classification"/> of the <see cref="Meeting"/>.
        /// </summary>
        public virtual Classification Classification { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Agenda"/> for the meeting.
        /// </summary>
        public virtual Agenda Agenda { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Record"/> for the meeting.
        /// </summary>
        public virtual Record RecordOfMeeting { get; set; }

        /// <summary>
        /// Gets the previous meeting.
        /// </summary>
        /// <remarks>Fetch a group's meetings that started before this meeting, then order by start date and return the latest.</remarks>
        /// <returns>The previous meeting.</returns>
        public Meeting PreviousMeeting =>
            Group.Meetings.Where(meeting => meeting.Start < Start)
                .OrderByDescending(meeting => meeting.Start)
                .FirstOrDefault();

        /// <summary>
        /// Gets a value indicating whether the meeting can be manually opened.
        /// </summary>
        public bool CanManuallyOpen
        {
            get
            {
                // A meeting can be manually opened if it is in the planned state, and if there are no other group
                // meetings that are in the open state (otherwise meeting are opened automatically when the other
                // meeting is closed).
                return Status == MeetingStatus.Planned &&
                    Group.Meetings.Any(otherMeeting => otherMeeting.Status == MeetingStatus.Open) == false;
            }
        }

        /// <summary>
        /// Change meeting dates
        /// </summary>
        /// <param name="start">The start date.</param>
        /// <param name="end">The end date.</param>
        /// <exception cref="ArgumentException">Thrown when the start date is greater than the end date.</exception>
        public void ChangesDates(DateTime start, DateTime end)
        {
            if (start <= end)
            {
                Start = start;
                End = end;
            }
            else
            {
                throw new ArgumentException("Start date cannot be set to after end date");
            }
        }

        /// <summary>
        /// Return a string representation of the <see cref="Meeting"/>.
        /// </summary>
        /// <returns>String representation of the <see cref="Meeting"/>.</returns>
        public override string ToString()
        {
            return $"{Group} Meeting {Number}";
        }

        /// <summary>
        /// Close the <see cref="Meeting"/>.
        /// </summary>
        public void Close()
        {
            Status = MeetingStatus.Closed;
        }
    }
}
