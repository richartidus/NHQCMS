using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using Nato.Cms.App.Web.Models.Releasabilities;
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
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Required]
        public DateTime Start { get; set; }

        /// <summary>
        /// Gets or sets the meeting end date.
        /// </summary>
        [DisplayName("End Date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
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
        /// Gets or sets a drop down list of releasabilities.
        /// </summary>
        public SelectList Releasabilities { get; set; }

        /// <summary>
        /// Gets or sets the Originators Choice releasability.
        /// </summary>
        /// <remarks>Used in JS to work out when Originators Choice has been selected.</remarks>
        public Releasability OriginatorsChoiceReleasability { get; set; }

        /// <summary>
        /// Gets or sets the selected communities/nations for Originators Choice (if selected as a releasability).
        /// </summary>
        [DisplayName("Originators Choice")]
        public ReleasabilityMembersViewModelModal OriginatorsChoice { get; set; }
            = new ReleasabilityMembersViewModelModal();

        /// <summary>
        /// Gets or sets the database ID of the releasability for the meeting.
        /// </summary>
        [Required]
        [DisplayName("Releasability")]
        public int ReleasabilityId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the Meeting has a Record of Meeting.
        /// </summary>
        public bool HasRecordOfMeeting { get; set; }

        /// <summary>
        /// Gets or sets the model containing action drop-down options for the meeting list page.
        /// </summary>
        public MeetingDropDownViewModel MeetingDropDownModel { get; set; }
    }
}
