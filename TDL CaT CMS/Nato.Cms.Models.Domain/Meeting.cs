using Nato.Cms.Models.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents the physical sit down meeting of a meeting period
    /// </summary>
    public class Meeting : DataStoreEntityBase
    {
        /// <summary>
        /// Contains the status used to determine whether a meeting is open, closed or pending.
        /// </summary>
        public MeetingStatus Status { get; set; }

        /// <summary>
        /// Member variable for property <see cref="Start"/>
        /// </summary>
        private DateTime m_StartDate = default(DateTime);

        /// <summary>
        /// Member variable for property <see cref="End"/>
        /// </summary>
        private DateTime m_EndDate = default(DateTime);

        /// <summary>
        /// Planned start time for the meeting
        /// </summary>
        [DataType(DataType.Date)]
        public DateTime Start
        {
            get
            { return m_StartDate; }

            protected set
            {
                if (value == DateTime.MinValue || value == DateTime.MaxValue)
                    throw new ArgumentException("Start");


                m_StartDate = value;
            }
        }

        /// <summary>
        /// Planned end time for the meeting
        /// </summary>
        [DataType(DataType.Date)]
        public DateTime End
        {
            get
            {
                return m_EndDate;
            }
            protected set
            {
                if (value == DateTime.MinValue || value == DateTime.MaxValue)
                    throw new ArgumentException("End");

                
                m_EndDate = value;
            }

        }

        /// <summary>
        /// Change meeting dates
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        public void ChangesDates(DateTime start,DateTime end)
        {
            if(start<end)
            {
                this.Start = start;
                this.End = end;
            }
            else
            {
                throw new ArgumentException("Start date cannot be set to after end date");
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
        public virtual CapabilityTeam Group
        {
            get;
            protected set;
        }

        public void Close()
        {
            End = DateTime.Now;
            Status = MeetingStatus.Closed;
        }

        /// <summary>
        /// EF Constructor
        /// </summary>
        protected Meeting() { }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="number">Meeting number</param>
        /// <param name="id">Id of the meeting</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "Supressed warning as property is only virtual due to Entity framework")]
        public Meeting(int number, DateTime start, DateTime end, CapabilityTeam capabilityTeam, int id = default(int))
            : base(id)
        {
            Number = number;
            Group = capabilityTeam;
            ChangesDates(start, end);

        }

    }
}
