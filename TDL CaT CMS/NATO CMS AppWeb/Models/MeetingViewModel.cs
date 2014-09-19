using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// View model for the meeting class
    /// </summary>
    public class MeetingViewModel
    {

        /// <summary>
        /// Id of the meeting
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Number of the meeting
        /// </summary>
        public int Number { get; set; }

        /// <summary>
        /// Meeting Start Time
        /// </summary>
        public DateTime Start { get; set; }

        /// <summary>
        /// Meeting End date
        /// </summary>
        public DateTime End { get; set; }
        
        /// <summary>
        /// Id of the host
        /// </summary>
        public int HostId { get; set; }

        /// <summary>
        /// Name of the host
        /// </summary>
        public string HostName { get; set; }

        /// <summary>
        /// Id of the group holding the meeting
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Location of the meeting
        /// </summary>
        public string Location { get; set; }

    }
}
