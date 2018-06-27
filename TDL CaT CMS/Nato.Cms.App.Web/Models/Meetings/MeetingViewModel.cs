using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Meetings
{
    /// <summary>
    /// View model for <see cref="Meeting"/>.
    /// </summary>
    public class MeetingViewModel
    {
        /// <summary>
        /// Gets or sets the database ID of the meeting.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the number of the meeting.
        /// </summary>
        [Required]
        [DisplayFormat(DataFormatString = "{0:D2}")]
        public int Number { get; set; }

        /// <summary>
        /// Gets or sets the meeting start date.
        /// </summary>
        [DisplayName("Start Date")]
        [DataType(DataType.Date)]
        [Required]
        public DateTime Start { get; set; }

        /// <summary>
        /// Gets or sets the meeting end date.
        /// </summary>
        [DisplayName("End Date")]
        [DataType(DataType.Date)]
        [Required]
        public DateTime End { get; set; }

        /// <summary>
        /// Gets or sets the database ID of the host.
        /// </summary>
        [DisplayName("Host")]
        [Required]
        public int? HostId { get; set; }

        /// <summary>
        /// Gets or sets the display name of the host.
        /// </summary>
        [DisplayName("Host")]
        public string HostName { get; set; }

        /// <summary>
        /// Gets or sets the Database ID of the group holding the meeting.
        /// </summary>
        [DisplayName("Group")]
        [Required]
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the location of the meeting.
        /// </summary>
        [Required]
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets a drop down list of hosts.
        /// </summary>
        public SelectList AvailableHosts { get; set; }

        /// <summary>
        /// Gets or sets the meeting state.
        /// </summary>
        public MeetingStatus MeetingState { get; set; }

        /// <summary>
        /// Gets or sets the releasability for the meeting.
        /// </summary>
        [Required]
        [DisplayName("Releasability")]
        public ReleasabilityEditorModel Releasability { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="Classification"/> of the <see cref="Meeting"/>
        /// </summary>
        [Required]
        [Display(Name = "Classification")]
        public int? ClassificationId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="SelectList"/> of <see cref="Classification"/>s.
        /// </summary>
        public SelectList Classifications { get; set; }

        /// <summary>
        /// Gets or sets the model containing action drop-down options for the meeting list page.
        /// </summary>
        public MeetingDropDownViewModel MeetingDropDownModel { get; set; }
    }
}
