using System;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    public class RevisionHistoryViewModel
    {
        public int MeetingNumber { get; set; }
        public int RevisionNumber { get; set; }
        public DateTime RevisionDate { get; set; }
        public CapabilityTeamDocumentRevision DocFile { get; set; }
        public bool linkAvailable { get; set; }
    }
}