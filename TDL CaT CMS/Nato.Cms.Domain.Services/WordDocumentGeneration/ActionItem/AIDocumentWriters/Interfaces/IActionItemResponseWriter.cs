using System.Collections.Generic;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem.AIDocumentWriters.Interfaces
{
    public interface IActionItemResponseWriter
    {
        Style ResponseStyle();

        Style NewResponseStyle();

        List<Paragraph> WriteParagraph(
            IEnumerable<XElement> responses,
            UnitOfWork unitOfWork,
            WordprocessingDocumentFacade wordDocument,
            DocumentSharePointConnector sharePoint,
            User currentUser,
            bool withLinks = false);
    }
}
