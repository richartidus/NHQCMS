using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class HomeGroupLinkViewModel
    {
        public int Id { get; set; }
        public int? GroupID { get; set; }
        public string DisplayText { get; set; }
        public string RedirectLink { get; set; }
    }
}