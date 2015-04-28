using File = Microsoft.SharePoint.Client.File;

namespace Nato.Cms.SharePoint
{
    public static class SharePointFileExtensions
    {
        public static bool ConvertsToPdf(this File file)
        {
            return WasValidator.CanConvertFile(file);
        }
    }
}
