using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.App.Web.Models
{
    public class RevisionViewModel
    {
        public int Id { get; set; }

        [DisplayName("Revision Number")]
        public int RevisionNumber { get; set; }

        [DisplayName("Meeting")]
        [DisplayFormat(DataFormatString = "{0:D2}")]
        public int MeetingNumber { get; set; }

        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}")]
        public DateTime? Date { get; set; }

        [DisplayName("Electronic Copy")]
        public string FileName { get; set; }

        public int? FileId { get; set; }

        public int? PublishedOriginalFileId { get; set; }

        public bool AddedAtThisMeeting { get; set; }
    }
}
