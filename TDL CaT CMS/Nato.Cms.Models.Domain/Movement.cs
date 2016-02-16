using System;

namespace Nato.Cms.Models.Domain
{
    public class Movement : DataStoreEntityBase
    {
        protected Movement()
        {
        }

        public Movement(ChangeProposal changeProposal, Section section, Meeting meeting, int id = default(int))
            : base(id)
        {
            ChangeProposal = changeProposal;
            Section = section;
            MovedTime = DateTime.UtcNow;
            Meeting = meeting;
        }

        public virtual Meeting Meeting { get; set; }

        public virtual Section Section { get; set; }

        public virtual ChangeProposal ChangeProposal { get; set; }

        public DateTime MovedTime { get; set; }
    }
}
