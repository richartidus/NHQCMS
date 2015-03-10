using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Nato.Cms.Models.Domain
{
    public class HomeGroupLinkModel
    {
        public int LinkId { get; set; }
        public string DisplayText { get; set; }
        public string RedirectLink { get; set; }
    }
}
