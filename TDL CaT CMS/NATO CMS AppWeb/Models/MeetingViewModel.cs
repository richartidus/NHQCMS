using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Web.Mvc;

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
        [Required]
        [DisplayFormat(DataFormatString = "{0:D2}")]
        public int Number { get; set; }

        /// <summary>
        /// Meeting Start Time
        /// </summary>
        [DisplayName("Start Date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Required]
        public DateTime Start { get; set; }

        /// <summary>
        /// Meeting End date
        /// </summary>
        [DisplayName("End Date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Required]
        public DateTime End { get; set; }

        /// <summary>
        /// Id of the host
        /// </summary>
        [DisplayName("Host")]
        [Required]
        public int? HostId { get; set; }

        /// <summary>
        /// Display name of the host
        /// </summary>
        [DisplayName("Host")]
        public string HostName { get; set; }

        /// <summary>
        /// Id of the group holding the meeting
        /// </summary>
        [DisplayName("Group")]
        [Required]
        public int GroupId { get; set; }

        /// <summary>
        /// Location of the meeting
        /// </summary>
        [DisplayName("Location")]
        [Required]
        public string Location { get; set; }

        /// <summary>
        /// List of hosts to select from
        /// </summary>
        public SelectList AvailableHosts { get; set; }

        public string GroupName { get; set; }
        
        /// <summary>
        /// Look here for the set meeting state.
        /// </summary>
        public MeetingStatus MeetingState { get; set; }

        /// <summary>
        /// Is populated when a meeting has a Record of Meeting or Agenda Item.
        /// </summary>
        public bool HasExistingReports { get; set; }

        /// <summary>
        /// Drop down list of Releasabilities.
        /// </summary>
        public SelectList Releasabilities { get; set; }

        /// <summary>
        /// Originators Choice releasability, used in JS to work out when Originators Choice has been selected.
        /// </summary>
        public Releasability OriginatorsChoiceReleasability { get; set; }

        /// <summary>
        /// Selected communities/nations for Originators Choice (if selected as a releasability).
        /// </summary>
        [DisplayName("Originators Choice")]
        public ReleasabilityMembersViewModelModal OriginatorsChoice { get; set; }

        /// <summary>
        /// The releasability of the new meeting.
        /// </summary>
        [Required]
        [DisplayName("Releasability")]
        public int? ReleasabilityId { get; set; }

        /// <summary>
        /// If true, then the option to open the meeting should be given.
        /// </summary>
        public bool OpenMeeting { get; set; }

        /// <summary>
        /// Status of the Meeting, i.e. Open, Planned, Closed.
        /// </summary>
        public MeetingStatus MeetingStatus { get; set; }
        
        /// <summary>
        /// True if the Meeting has a Record of Meeting.
        /// </summary>
        public bool HasRecordOfMeeting { get; set; }

         /// <summary>
        /// True if the Meeting has a Record of Meeting.
        /// </summary>
        public bool HasRecordOfMeeting { get; set; }

    }
}
