using System.Collections.Generic;
using Nato.Cms.Models.Domain;
using Group = Nato.Cms.Models.Domain.Group;

namespace Nato.Cms.App.Web.Models
{
    public class DocumentGenerationViewModel
    {
        public List<string> Dnco { get; set; }

        public Meeting Meeting { get; set; }

        public ConfigurationItem Item { get; set; }

        public Group Group { get; set; }

        public Dictionary<string,string> DocRelevancies { get; set; }

        public string DocRelevancy { get; set; }

        public DocumentFile Document { get; set; }

        public DocumentType DocType { get; set; }

        public List<ConfigurationItem> Items { get; set; }

        public Classification Classification { get; set; }

        public List<Classification> Classifications { get; set; }

        public Releasability Releasability { get; set; }

        public List<Releasability> Releasabilities { get; set; }

        public string Title { get; set; }

        public string DocNumber { get; set; }

        public Dictionary<int, int> ConfigNumbers { get; set; }

        public int ConfigNumber { get; set; }

        public string Nation { get; set; }

        public List<DocumentFile> DocumentLink { get; set; }

        public int? MlNumber { get; set; }
    }
}