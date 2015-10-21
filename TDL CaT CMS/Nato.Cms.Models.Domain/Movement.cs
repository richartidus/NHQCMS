using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nato.Cms.Models.Domain
{
    public class Movement : DataStoreEntityBase
    {
        public virtual Meeting Meeting { get; set; }

        public virtual Section Section { get; set; }

        public virtual ChangeProposal ChangeProposal { get; set; }

        public DateTime MovedTime { get; set; }

        protected Movement() { }

        public Movement(ChangeProposal changeProposal, Section section, Meeting meeting, int id = default(int)) : base(id)
        {
            ChangeProposal = changeProposal;
            Section = section;
            MovedTime = DateTime.UtcNow;
            Meeting = meeting;
        }
    }
}
