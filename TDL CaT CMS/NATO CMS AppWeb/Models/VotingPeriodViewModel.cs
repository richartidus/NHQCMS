using Nato.Cms.Models.Domain;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    public class VotingPeriodViewModel
    {
        public int Id { get; set; }

        public int GroupId { get; set; }
        
        /// <summary>
        /// Name of the group
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// Determine if the Group of the meeting is for a <see cref="CapabilityTeam"/>
        /// </summary>
        public bool MeetingForCapabilityTeam 
        {
            get
            {
                return Group is CapabilityTeam;
            }
        }

        /// <summary>
        /// Group that the meeting is for
        /// </summary>
        public Group Group { get; set; }

        [DisplayName("Period Start")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Required]
        public DateTime StartDate { get; set; }

        [DisplayName("Period End")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        [Required]
        public DateTime EndDate { get; set; }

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