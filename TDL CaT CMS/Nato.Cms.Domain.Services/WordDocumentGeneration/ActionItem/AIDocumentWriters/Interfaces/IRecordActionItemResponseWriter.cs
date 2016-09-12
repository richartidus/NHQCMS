using System.Collections.Generic;
using System.Xml.Linq;
using DocumentFormat.OpenXml.Wordprocessing;
using Nato.Cms.Common.WordAutomation.Xml.DocumentGeneration;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem.AIDocumentWriters.Interfaces
{
    public interface IRecordActionItemResponseWriter
    {
        Style ResponseStyle();

        Style NewResponseStyle();

        List<Paragraph> WriteParagraph(
            IEnumerable<XElement> responses,
            UnitOfWork unitOfWork,
            WordprocessingDocumentFacade wordDocument,
            User currentUser,
            bool withLinks = false);
    }
}
