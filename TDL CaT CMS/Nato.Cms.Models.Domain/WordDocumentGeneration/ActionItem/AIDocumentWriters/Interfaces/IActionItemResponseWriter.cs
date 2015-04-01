using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Nato.Cms.Models.Domain.WordDocumentGeneration.ActionItem.AIDocumentWriters.Interfaces
{
    public interface IActionItemResponseWriter
    {
        Style ResponseStyle();
        Style NewResponseStyle();
        List<Paragraph> WriteParagraph(IEnumerable<XElement> responses);
    }
}
