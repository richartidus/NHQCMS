using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.WordDocumentModels
{
    public class WDAgenda
    {
        public IEnumerable<WDSectionHeader> WDSectionHeader { get; set; }
    }
}
