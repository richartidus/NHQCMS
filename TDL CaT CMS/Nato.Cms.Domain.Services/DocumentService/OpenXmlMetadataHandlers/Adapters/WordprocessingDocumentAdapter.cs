using DocumentFormat.OpenXml.Packaging;
using Nato.Cms.Domain.Services.DocumentService.Extensions;

namespace Nato.Cms.Domain.Services.DocumentService.OpenXmlMetadataHandlers.Adapters
{
    internal class WordprocessingDocumentAdapter
        : CommonOpenXmlAdapter<WordprocessingDocument>, IOpenXmlMetadataAdapter<WordprocessingDocument>
    {
        public WordprocessingDocumentAdapter(WordprocessingDocument document)
            : base(document)
        {
        }

        public WordprocessingDocument UnderlyingPackage
        {
            get { return Package; }
        }

        public string GetTitle()
        {
            return Package.PackageProperties.Title.GetWhitespaceAsNull();
        }

        public void SetTitle(string title)
        {
            Package.PackageProperties.Title = title;
        }
    }
}
