using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.App.Web.Models.Interfaces;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    /// <summary>
    /// Represents a voting period.
    /// </summary>
    public class VotingPeriodViewModel : INewMeetingDateViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="VotingPeriodViewModel"/> class.
        /// </summary>
        /// <param name="votingPeriod">Voting period to construct the view model with.</param>
        public VotingPeriodViewModel(VotingPeriod votingPeriod)
        {
            Id = votingPeriod.Id;
            Status = votingPeriod.Status;
            GroupId = votingPeriod.Meeting.Group.Id;
            MeetingId = votingPeriod.MeetingId;
            MeetingNumber = votingPeriod.Meeting.Number;
            MeetingStartDate = votingPeriod.Meeting.Start;
            MeetingEndDate = votingPeriod.Meeting.End;
            VotingPeriodStartDate = votingPeriod.PeriodStart;
            VotingAssociationEndDate = votingPeriod.VotingAssociationDate;
            VotingPeriodEndDate = votingPeriod.PeriodEnd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VotingPeriodViewModel"/> class.
        /// </summary>
        /// <param name="meeting">Meeting to construct the view model with.</param>
        public VotingPeriodViewModel(Meeting meeting)
        {
            MeetingId = meeting.Id;
            MeetingNumber = meeting.Number;
            MeetingStartDate = meeting.Start;
            MeetingEndDate = meeting.End;
            VotingPeriodStartDate = DateTime.UtcNow.Date;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="VotingPeriodViewModel"/> class.
        /// </summary>
        /// <remarks>Constructor for MVC.</remarks>
        public VotingPeriodViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the voting period identifier.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the voting period status.
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets group that the meeting is for.
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Gets or sets the meeting identifier that the voting period is for.
        /// </summary>
        [Required]
        [DisplayName("Meeting")]
        public int MeetingId { get; set; }

        /// <summary>
        /// Gets or sets the meeting number that the voting period is for.
        /// </summary>
        public int MeetingNumber { get; set; }

        /// <summary>
        /// Gets or sets the meeting start date.
        /// </summary>
        [DisplayName("Meeting Start Date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTimeOffset MeetingStartDate { get; set; }

        /// <summary>
        /// Gets or sets the meeting end date.
        /// </summary>
        [DisplayName("Meeting End Date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTimeOffset MeetingEndDate { get; set; }

        /// <summary>
        /// Gets or sets the voting period start date.
        /// </summary>
        [DisplayName("Voting Period Start Date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Required]
        public DateTimeOffset VotingPeriodStartDate { get; set; }

        /// <summary>
        /// Gets or sets the voting period document association end date.
        /// </summary>
        [DisplayName("Document Voting Association End Date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Required]
        public DateTimeOffset VotingAssociationEndDate { get; set; }

        /// <summary>
        /// Gets or sets the voting period end date.
        /// </summary>
        [DisplayName("Voting Period End Date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Required]
        public DateTimeOffset VotingPeriodEndDate { get; set; }
    }
}
