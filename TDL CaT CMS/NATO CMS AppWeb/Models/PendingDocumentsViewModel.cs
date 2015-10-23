using System.Collections.Generic;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Models
{
    public class PendingDocumentsViewModel
    {
        private IEnumerable<PendingDocumentDetailsViewModel> m_pendingDocuments = new List<PendingDocumentDetailsViewModel>();
        
        public string Group { get; set; }
        public string Nation { get; set; }
        public Role UserRole { get; set; }

        public IEnumerable<PendingDocumentDetailsViewModel> PendingDocuments
        {
            get { return m_pendingDocuments; }
            set { m_pendingDocuments = value; }
        }
    }

    public class PendingDocumentDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}