using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Borwell.Library.Xml.DocumentGeneration;

namespace BusinessLogicLayer.Reporting.WordDocumentGeneration.AgendaDocumentWriters.Interfaces
{
    interface IWordDocumentStyler
    {
        void AppendStylesToWordDocument(WordprocessingDocumentFacade wordDocument);
    }
}
