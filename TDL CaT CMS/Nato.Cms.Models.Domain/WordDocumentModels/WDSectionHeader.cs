using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWreiters.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.WordDocumentModels
{
    public class WDSectionHeader : INatoBusinessObject
    {
        public int Order { get; set; }

        public string Title { get; set; }

        public IEnumerable<WDAgendaItem> WDAgendaItem { get; set; }
    }
}
