using Nato.Cms.App.Web.Models.Interfaces;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    public class VotingPeriodViewModel : INewMeetingDateViewModel
    {
        public int Id { get; set; }

        /// <summary>
        /// Group that the meeting is for
        /// </summary>
        public int GroupId { get; set; }

        [DisplayName("Period Start")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Required]
        public DateTime VotingPeriodStartDate { get; set; }

        [DisplayName("Period End")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Required]
        public DateTime VotingPeriodEndDate { get; set; }

        public string Status { get; set; }

        public SelectList Meetings { get; set; }

        [Required]
        [DisplayName("Meeting")]
        public int MeetingId { get; set; }

        /// <summary>
        /// Used to show the meeting number in views instead of the DB ID number.
        /// </summary>
        public int MeetingNumber { get; set; }

        [DisplayName("Document Voting Association End")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Required]
        public DateTime VotingAssociationEndDate { get; set; }
    }
}
