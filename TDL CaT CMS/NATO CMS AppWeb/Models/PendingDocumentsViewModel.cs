using System.Collections.Generic;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    public class PendingDocumentsViewModel
    {
        public int docId{ get; set; }
        public string Name { get; set; }
        public string Group { get; set; }
        public string Nation { get; set; }
        public int Role { get; set; }
    }
}