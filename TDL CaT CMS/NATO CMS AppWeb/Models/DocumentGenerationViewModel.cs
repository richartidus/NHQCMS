using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    public class DocumentGenerationViewModel
    {
        private DocumentNumberComponentOrdering dnco { get; set; }

        private Meeting meeting { get; set; }

        private ConfigurationItem item { get; set; }

        private Group group { get; set; }

        private DocumentRelevancy docRelevancy { get; set; }

        private DocumentRevision revision { get; set; }

        private DocumentType docType { get; set; }
    }
}