using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.ActionItem.AIDocumentWriters.Interfaces
{
    public interface IActionItemReferenceWriter
    {
        Style ReferenceStyle();
        Paragraph WriteParagraph(string reference);
    }
}
