using System;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models
{
    public class RevisionHistoryViewModel
    {
        public int MeetingNumber { get; set; }

        public int RevisionNumber { get; set; }

        public DateTime RevisionDate { get; set; }

        public Revision DocFile { get; set; }

        public bool linkAvailable { get; set; }
    }
}
