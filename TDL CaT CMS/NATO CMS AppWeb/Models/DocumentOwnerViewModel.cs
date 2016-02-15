using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class DocumentOwnerViewModel
    {
        public int Id { get; set; }

        public string Abbreviation { get; set; }

        public bool IsIncluded { get; set; }
    }
}