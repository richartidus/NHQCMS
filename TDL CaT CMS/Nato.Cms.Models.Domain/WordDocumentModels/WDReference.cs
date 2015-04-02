using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWriters.Interfaces;

namespace Nato.Cms.Models.Domain.WordDocumentModels
{
    public class WDReference 
    {
        public int Order { get; set; }

        public string Title { get; set; }
    }
}
