using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class DocumentDetailsSummaryViewModel
    {
        public int Id { get; set; }

        [DisplayName("Number")]
        public string DocumentNumber { get; set; }
        public string Title { get; set; }
        public string Classification { get; set; }
        public string Releasability { get; set; }
    }
}