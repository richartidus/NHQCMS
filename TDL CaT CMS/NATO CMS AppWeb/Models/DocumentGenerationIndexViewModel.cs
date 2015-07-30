using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    public class DocumentGenerationIndexViewModel
    {
        public IEnumerable<Group> AvailableGroups { get; set; }
        public IEnumerable<DocumentType> AvailableDocumentTypes { get; set; }

        public DocumentGenerationIndexViewModel()
        {
            AvailableDocumentTypes = new List<DocumentType>();
        }
    }
}