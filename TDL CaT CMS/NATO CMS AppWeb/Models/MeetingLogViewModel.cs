using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Models
{
    public class MeetingLogViewModel
    {
        /// <summary>
        /// Id of the meeting to be posted back.
        /// </summary>
        public int Id { get; set; }

        public List<MeetingLogRevisionsForDate> DocumentRevisions { get; set; }

        public string GroupName { get; set; }

        public int MeetingNumber { get; set; }

        public IEnumerable<Cms.Models.Domain.DocumentType> DocumentType { get; set; }

        public List<SelectListItem> OtherMeetings { get; set; }
    }
}