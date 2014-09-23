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
    public class Meeting : DataStoreEntityBase<Meeting, int>
    {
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
                else if (End != default(DateTime) && value > End)
                    throw new ArgumentException("Start date cannot be after end date", "Start");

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
                else if (Start != default(DateTime) && value < Start)
                    throw new ArgumentException("End date cannot be before start", "End");
                
                m_EndDate = value;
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
        public int HostId { get; set; }

        /// <summary>
        /// Hosts of the meeting
        /// </summary>
        public virtual Nation Host { get; set; }

        /// <summary>
        /// Database id of the group
        /// </summary>
        public int GroupId { get; set; }
        
        /// <summary>
        /// Group holding the meeting       
        /// </summary>
        public virtual Group Group
        {
            get;
            protected set;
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
        internal Meeting(int number,DateTime start,DateTime end, Group group, int id = default(int))
            : base(id)
        {
            Number = number;
            Group = group;
            Start = start;
            End = end;
        }

    }
}
