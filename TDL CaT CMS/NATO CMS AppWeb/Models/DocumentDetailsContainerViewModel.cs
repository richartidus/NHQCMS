using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class DocumentDetailsContainerViewModel
    {
        public DocumentDetailsSummaryViewModel Summary { get; set; }
        public IEnumerable<DocumentDetailsRevisionViewModel> Revisions { get; set; }
    }
}