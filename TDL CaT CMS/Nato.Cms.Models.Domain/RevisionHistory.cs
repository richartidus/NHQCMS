using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class RevisionHistory:DataStoreEntityBase<RevisionHistory,int>
    {
        [ForeignKey("DocFile")]
        public int OriginalDocumentId { get; private set; }

        [ForeignKey("DocFile")]
        public int ThisDocumentId { get; private set; }

        public DateTime RevisionDate { get; private set; }

        [ForeignKey("Meeting")]
        public int MeetingId { get; private set; }

        public int Revision { get; private set; }

        protected RevisionHistory() { }

        public RevisionHistory(int meetingId, int originalDocId, int revision,int thisDocId)
        {
            MeetingId = meetingId;
            OriginalDocumentId = originalDocId;
            RevisionDate = DateTime.UtcNow;
            Revision = revision;
            ThisDocumentId = thisDocId;
        }

        public virtual DocumentFile DocFile { get; set; }

        public virtual Meeting Meeting { get; set; }
    }
}
