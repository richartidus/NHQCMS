using Microsoft.SharePoint.Client;

namespace Nato.Cms.App.Web.Models.Documents
{
    public class DocumentsDraftViewModel
    {
        public int DocumentId { get; set; }

        public bool SharePointFileExists { get; set; }
        public CheckOutType CheckOutType { get; set; }
        public string CheckedOutTo { get; set; }
    }
}