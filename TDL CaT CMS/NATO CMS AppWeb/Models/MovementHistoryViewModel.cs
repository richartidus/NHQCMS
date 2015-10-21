using System;
using Nato.Cms.Models.Domain;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    public class MovementHistoryViewModel
    {

        [DisplayName("Movement Date")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime MovedTime { get; set; }

        public int ChangeProposalId { get; set; }
        [DisplayName("Movement")]
        public int MovementId { get; set; }
        [DisplayName("Meeting")]
        public int MeetingId { get;set; }

        public SelectList Meetings { get; set; }
   
        public  SelectList Sections { get; set; }

        public string ChangeProposalName { get; set; }

    }
}