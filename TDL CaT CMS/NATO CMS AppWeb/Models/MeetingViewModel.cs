using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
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
        [DisplayName("Start Date")]
        [DisplayFormat(DataFormatString="{0:dd/MM/yyyy}",ApplyFormatInEditMode=true)]
        public DateTime Start { get; set; }

        /// <summary>
        /// Meeting End date
        /// </summary>
        [DisplayName("End Date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime End { get; set; }
        
        /// <summary>
        /// Id of the host
        /// </summary>
        [DisplayName("Host")]
        public int HostId { get; set; }

        /// <summary>
        /// Name of the host
        /// </summary>
        [DisplayName("Host")]
        public string HostName { get; set; }

        /// <summary>
        /// Id of the group holding the meeting
        /// </summary>
        [DisplayName("Group")]
        public int GroupId { get; set; }

        /// <summary>
        /// Location of the meeting
        /// </summary>
        [DisplayName("Location")]
        public string Location { get; set; }

    }
}
