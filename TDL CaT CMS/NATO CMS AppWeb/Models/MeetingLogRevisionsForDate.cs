using System;
using System.Collections.Generic;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    public class MeetingLogRevisionsForDate
    {
        public MeetingLogRevisionsForDate()
        {
            Revisions = new List<Revision>();
        }

        public DateTime DateTime { get; set; }

        public List<Revision> Revisions { get; set; }
    }
}
