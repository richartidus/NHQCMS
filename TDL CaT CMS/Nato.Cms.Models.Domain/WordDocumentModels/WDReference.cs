using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWreiters.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nato.Cms.Models.Domain.WordDocumentModels
{
    public class WDReference : INatoBusinessObject
    {
        public int Order { get; set; }

        public string Title { get; set; }
    }
}
