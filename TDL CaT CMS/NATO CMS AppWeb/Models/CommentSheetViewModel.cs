using System;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    public class CommentSheetViewModel
    {
        [DisplayFormat(DataFormatString = "{0:D2}")]
        public int MeetingNumber { get; set; }
        public string Nation { get; set; }
        public string Name { get; set; }
        public RevisionStatus Status { get; set; }
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime? AcceptedDate { get; set; }
        public int? FileId { get; set; }
    }
}