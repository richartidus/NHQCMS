using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;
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
        private DateTime m_EndDate = default(DateTime);

        /// <summary>
        /// Member variable for property <see cref="Start"/>
        /// </summary>
        private DateTime m_StartDate = default(DateTime);

        /// <summary>
        /// EF Constructor
        /// </summary>
        protected Meeting()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="number">Meeting number</param>
        /// <param name="id">Id of the meeting</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage(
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
        /// Contains the status used to determine whether a meeting is open, closed or pending.
        /// </summary>
        public MeetingStatus Status { get; set; }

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
                return m_StartDate.Date;
            }

            protected set
            {
                if (value == DateTime.MinValue || value == DateTime.MaxValue)
                {
                    throw new ArgumentException(
                        $"{nameof(Start)} cannot be {nameof(DateTime.MinValue)} or {nameof(DateTime.MaxValue)}.",
                        nameof(Start));
                }

                m_StartDate = value.Date;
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
                return m_EndDate.Date.AddDays(1).AddSeconds(-1);
            }

            protected set
            {
                if (value == DateTime.MinValue || value == DateTime.MaxValue)
                {
                    throw new ArgumentException(
                        $"{nameof(End)} cannot be {nameof(DateTime.MinValue)} or {nameof(DateTime.MaxValue)}.",
                        nameof(End));
                }

                m_EndDate = value.Date;
            }
        }

        /// <summary>
        /// Meeting number for the application
        /// </summary>
        public int Number { get; set; }

        /// <summary>
        /// Location of the meeting
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// Database id of the host
        /// </summary>
        public int? HostId { get; set; }

        /// <summary>
        /// Hosts of the meeting
        /// </summary>
        public virtual DocumentOwner Host { get; set; }

        /// <summary>
        /// Database id of the group
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Group holding the meeting
        /// </summary>
        public virtual Group Group { get; protected set; }

        /// <summary>
        /// Gets or sets the <see cref="Releasability"/> of the meeting.
        /// </summary>
        public virtual Releasability Releasability { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Agenda"/> for the meeting.
        /// </summary>
        public virtual Agenda Agenda { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Report"/> for the meeting.
        /// </summary>
        public virtual Report RecordOfMeeting { get; set; }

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
        /// Change meeting dates
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        public void ChangesDates(DateTime start, DateTime end)
        {
            if (start < end)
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

        public void Close()
        {
            End = DateTime.Now;
            Status = MeetingStatus.Closed;
        }
    }
}
