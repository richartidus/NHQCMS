namespace Nato.Cms.App.Web.Models
{
    public class FilterDocumentsViewModel
    {
        public int ActionItemId { get; set; }

        public int DocumentType { get; set; }

        public int DocumentGroup { get; set; }

        public bool LimitToLastTwoMeetings { get; set; }
    }
}
