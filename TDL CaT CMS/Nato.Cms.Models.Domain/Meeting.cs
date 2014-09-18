using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    /// <summary>
    /// Represents the physical sit down meeting of a meeting period
    /// </summary>
    public class Meeting:DataStoreEntityBase<Meeting,int>
    {
        
        
        /// <summary>
        /// Planned start time for the meeting
        /// </summary>
        public DateTime Start { get; set; }

        /// <summary>
        /// Planned end time for the meeting
        /// </summary>
        public DateTime End { get; set; }

        /// <summary>
        /// Meeting number for the application
        /// </summary>
        public int Number { get; set; }

        /// <summary>
        /// Location of the meeting 
        /// </summary>
        public string Location { get; set; }

        /// <summary>
        /// Hosts of the meeting
        /// </summary>
        public virtual Nation Hosts { get; set; }

        /// <summary>
        /// EF Constructor
        /// </summary>
        protected Meeting() { }
       
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="number">Meeting number</param>
        /// <param name="id">Id of the meeting</param>
        public Meeting(int number,int id = default(int)):base(id)
        {
            Number = number;
        }

    }
}
