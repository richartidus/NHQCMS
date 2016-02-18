using DocumentFormat.OpenXml.Wordprocessing;

namespace Nato.Cms.Domain.Services.WordDocumentGeneration.ActionItem.AIDocumentWriters.Interfaces
{
    public interface IActionItemReferenceWriter
    {
        Style ReferenceStyle();

        Paragraph WriteParagraph(string reference);
    }
}
