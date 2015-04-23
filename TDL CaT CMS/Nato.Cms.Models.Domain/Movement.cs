using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class Movement : DataStoreEntityBase
    {
        [ForeignKey("ChangeProposal")]
        public int ChangeProposalId { get; private set; }

        [ForeignKey("Section")]
        public int SectionId { get; private set; }

        [ForeignKey("Meeting")]
        public int MeetingId { get; private set; }

        public DateTime MovedTime { get; private set; }

        protected Movement() { }

        public void ChangeTime(DateTime time)
        {
            MovedTime = time;
        }

        public Movement(int cpId, int mId,int meetId, int id = default(int)) : base(id)
        {
            ChangeProposalId = cpId;
            SectionId = mId;
            MovedTime = DateTime.UtcNow;
            MeetingId = meetId;
        }

        public virtual Meeting Meeting { get; set; }

        public virtual Section Section { get; set; }

        public virtual ChangeProposal ChangeProposal { get; set; }
    }
}
