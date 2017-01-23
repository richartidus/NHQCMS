namespace Nato.Cms.App.Web.Models
{
    public class RevisionFileState
    {
        public int Id { get; set; }

        public int DocumentId { get; set; }

        public string DocumentNumber { get; set; }

        public bool HasDraftDatabase { get; set; }

        public bool HasDraftFile { get; set; }

        public bool HasPublishedDatabase { get; set; }

        public bool HasPublishedFile { get; set; }

        public bool HasPublishedOriginalDatabase { get; set; }

        public bool HasPublishedOriginalFile { get;set; }
    }
}
