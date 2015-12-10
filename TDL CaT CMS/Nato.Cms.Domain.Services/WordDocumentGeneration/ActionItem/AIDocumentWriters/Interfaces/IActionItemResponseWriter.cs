using System.Collections.Generic;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem.AIDocumentWriters.Interfaces
{
    public interface IActionItemResponseWriter
    {
        Style ResponseStyle();
        Style NewResponseStyle();
        List<Paragraph> WriteParagraph(IEnumerable<XElement> responses, UnitOfWork unitOfWork, WordprocessingDocumentFacade wordDocument, bool withLinks = false);
    }
}
