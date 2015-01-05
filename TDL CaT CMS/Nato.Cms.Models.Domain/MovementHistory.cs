using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class MovementHistory : DataStoreEntityBase<MovementHistory, int>
    {
        [ForeignKey("ChangeProp")]
        public int ChangePropId { get; private set; }

        [ForeignKey("Movemnt")]
        public int MovementId { get; private set; }

        public int MeetingId { get; private set; }

        public DateTime MovedTime { get; private set; }

        protected MovementHistory() { }

        public void ChangeTime(DateTime time)
        {
            MovedTime = time;
        }

        public MovementHistory(int cpId, int mId,int meetId, int id = default(int)) : base(id)
        {
            ChangePropId = cpId;
            MovementId = mId;
            MovedTime = DateTime.UtcNow;
            MeetingId = meetId;
        }

        public virtual Movement Movemnt { get; set; }

        public virtual ChangeProposal ChangeProp { get; set; }
    }
}
