namespace Nato.Cms.App.Web.Models.CloseMeeting
{
    public class DocumentNumberChangeViewModel
    {
        public int DocumentId { get; set; }

        public string CurrentDocumentNumber { get; set; }

        public string NewDocumentNumber { get; set; }

        public string DocumentType { get; set; }
    }
}