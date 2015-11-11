using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class MeetingLogRevisionsForDate
    {
        public DateTime DateTime { get; set; }

        public List<CapabilityTeamDocumentRevision> Revisions { get; set; }

        public MeetingLogRevisionsForDate()
        {
            Revisions = new List<CapabilityTeamDocumentRevision>();
        }
    }
}