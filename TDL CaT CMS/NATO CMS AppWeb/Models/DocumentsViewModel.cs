using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    public class DocumentsViewModel
    {
        public string Location { get; set; }
        public string Name { get; set; }
        public int Revision { get; set; }
        public string Group { get; set; }
        public FileStatus Status { get; set; }
        public int DocTypeId { get; set; }
        public int DocId { get; set; }
        public bool Available { get; set; }
    }
}