using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;

namespace Nato.Cms.Domain.Repositories.ModelMapping.Ac322DocumentAttachments
{
    class Ac322DocumentReferenceMap : Ac322DocumentAttachmentMap<Ac322DocumentReference>
    {
        public Ac322DocumentReferenceMap()
        {
            ToTable(nameof(Ac322DocumentReference));
        }
    }
}
