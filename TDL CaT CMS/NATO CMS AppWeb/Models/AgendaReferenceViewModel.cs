namespace Nato.Cms.App.Web.Models
{
    public class AgendaReferenceViewModel
    {
        public int Id { get; set; }

        public int RevisionId { get; set; }

        public string RevisionName { get; set; }

        public int GroupId { get; set; }

        public string Group { get; set; }

        public int TypeId { get; set; }

        public string Type { get; set; }

        // Below elements are used for saving a reference.
        public int Order { get; set; }

        public int AgendaId { get; set; }

        public int DocumentId { get; set; }
    }
}
