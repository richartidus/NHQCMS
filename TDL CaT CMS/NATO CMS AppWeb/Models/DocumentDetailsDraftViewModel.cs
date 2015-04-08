using Microsoft.SharePoint.Client;

namespace Nato.Cms.App.Web.Models
{
    public class DocumentDetailsDraftViewModel
    {
        public int DocumentId { get; set; }
        public CheckOutType CheckOutType { get; set; }
    }
}