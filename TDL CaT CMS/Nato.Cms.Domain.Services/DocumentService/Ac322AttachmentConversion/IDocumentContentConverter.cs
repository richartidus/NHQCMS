using System.IO;

namespace Nato.Cms.Domain.Services.DocumentService.Ac322AttachmentConversion
{
    interface IDocumentContentConverter
    {
        Stream ConvertToOpenXmlStream(Stream stream);
    }
}
