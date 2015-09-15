using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain
{
    public class VotingAssociation : DataStoreEntityBase
    {
        public virtual DateTime VotingAssociationDate { get; set; }

        public virtual Meeting Meeting { get; set; }
    }
}
