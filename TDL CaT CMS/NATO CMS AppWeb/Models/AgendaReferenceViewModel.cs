namespace Nato.Cms.App.Web.Models
{
    public class AgendaReferenceViewModel
    {
        public int RevisionId { get; set; }
        public string RevisionName { get; set; }

        // Below elements are used for saving a reference.
        public int Order { get; set; }
        public int AgendaId { get; set; }
    }
}