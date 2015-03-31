using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWreiters.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nato.Cms.Models.Domain.WordDocumentModels
{
    public class WDAgendaItem : INatoBusinessObject
    {
        public int Order { get; set; }

        public string Title { get; set; }

        public IEnumerable<WDReference> WDReferences { get; set; }

        public IEnumerable<WDAction> WDActions { get; set; }

        public IEnumerable<WDAction> WDActionItems { get; set; }
    }
}
