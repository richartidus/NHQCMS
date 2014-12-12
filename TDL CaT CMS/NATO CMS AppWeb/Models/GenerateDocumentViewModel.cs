using Nato.Cms.Models.Domain;
using System.Collections.Generic;

namespace Nato.Cms.App.Web.Models
{
    public class GenerateDocumentViewModel
    {
        public List<Group> Groups { get; set; }
        public List<DocumentType> DocumentTypes { get; set; }
        public int Id { get; set; }
    }
}