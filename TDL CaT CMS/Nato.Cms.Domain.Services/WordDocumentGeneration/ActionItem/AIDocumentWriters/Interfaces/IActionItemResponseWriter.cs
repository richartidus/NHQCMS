using System.Collections.Generic;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem.AIDocumentWriters.Interfaces
{
    public interface IActionItemResponseWriter
    {
        Style ResponseStyle();
        Style NewResponseStyle();
        List<Paragraph> WriteParagraph(IEnumerable<XElement> responses);
    }
}
