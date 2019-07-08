using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Meetings
{
    /// <summary>
    /// View model for the <see cref="Meeting"/> data table.
    /// </summary>
    public class MeetingSimpleViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingSimpleViewModel"/> class.
        /// </summary>
        public MeetingSimpleViewModel()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MeetingSimpleViewModel"/> class.
        /// </summary>
        /// <param name="meeting">The <see cref="Meeting"/> that is used to build the <see cref="MeetingSimpleViewModel"/>.</param>
        public MeetingSimpleViewModel(Meeting meeting)
        {
            Id = meeting.Id;
            Number = meeting.Number;
            HostName = meeting.Host.Name;
            Start = meeting.Start;
            End = meeting.End;
            Location = meeting.Location;
            Classification = meeting.Classification.Name;
            Releasability = meeting.Releasability.DisplayName;
            MeetingStatus = meeting.Status;
            MeetingDropDownModel = new MeetingDropDownViewModel(meeting);
        }

        /// <summary>
        /// Gets or sets the database ID of the <see cref="Meeting"/>.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the number of the <see cref="Meeting"/>.
        /// </summary>
        [Required]
        [DisplayFormat(DataFormatString = "{0:D2}")]
        public int Number { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Meeting"/> start date.
        /// </summary>
        [DisplayName("Start Date")]
        [DataType(DataType.Date)]
        [Required]
        public DateTime Start { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Meeting"/> end date.
        /// </summary>
        [DisplayName("End Date")]
        [DataType(DataType.Date)]
        [Required]
        public DateTime End { get; set; }

        /// <summary>
        /// Gets or sets the display name of the host.
        /// </summary>
        [DisplayName("Host")]
        public string HostName { get; set; }

        /// <summary>
        /// Gets or sets the location of the <see cref="Meeting"/>.
        /// </summary>
        [Required]
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="MeetingStatus"/>.
        /// </summary>
        public MeetingStatus MeetingStatus { get; set; }

        /// <summary>
        /// Gets or sets the releasability for the <see cref="Meeting"/>.
        /// </summary>
        [DisplayName("Releasability")]
        public string Releasability { get; set; }

        /// <summary>
        /// Gets or sets the Classification of the <see cref="Meeting"/>.
        /// </summary>
        [Required]
        public string Classification { get; set; }

        /// <summary>
        /// Gets or sets the model containing action drop-down options for the <see cref="Meeting"/> list page.
        /// </summary>
        public MeetingDropDownViewModel MeetingDropDownModel { get; set; }
    }
}