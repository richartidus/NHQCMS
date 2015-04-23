using System.Web;

namespace Nato.Cms.App.Web.Models.Documents
{
    public class DocumentCheckInViewModel
    {
        public int Id { get; set; }
        public string CheckInMessage { get; set; }
        public HttpPostedFileBase Document { get; set; }
    }
}