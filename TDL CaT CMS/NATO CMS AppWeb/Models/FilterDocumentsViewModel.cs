using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class FilterDocumentsViewModel
    {
        public int ActionItemId { get; set; }

        public int DocumentType { get; set; }

        public int DocumentGroup { get; set; }
    }
}