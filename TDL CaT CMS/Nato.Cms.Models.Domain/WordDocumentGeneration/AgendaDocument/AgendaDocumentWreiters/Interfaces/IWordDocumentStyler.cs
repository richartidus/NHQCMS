using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Nato.Cms.Library.Xml.DocumentGeneration;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.AgendaDocument.AgendaDocumentWreiters.Interfaces
{
    interface IWordDocumentStyler
    {
        void AppendStylesToWordDocument(WordprocessingDocumentFacade wordDocument);
    }
}
