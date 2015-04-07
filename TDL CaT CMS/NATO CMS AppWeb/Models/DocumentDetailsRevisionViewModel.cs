using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class DocumentDetailsRevisionViewModel
    {
        public int Number { get; set; }
        public int Meeting { get; set; }
        public string ApprovedDate { get; set; }
        public string FileName { get; set; }
        public string FullFileName { get; set; }
    }
}