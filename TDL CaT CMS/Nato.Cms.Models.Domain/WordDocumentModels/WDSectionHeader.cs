using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;

namespace Nato.Cms.Models.Domain.WordDocumentModels
{
    public class WDSectionHeader 
    {
        public int Order { get; set; }

        public string Title { get; set; }

        public IEnumerable<WDAgendaItem> WDAgendaItem { get; set; }
    }
}
