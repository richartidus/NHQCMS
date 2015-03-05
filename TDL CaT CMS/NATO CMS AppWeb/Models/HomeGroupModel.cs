using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI.HtmlControls;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    public class HomeGroupModel
    {
        public string GroupName { get; set; }
        public string WelcomeMessageHeader { get; set; }
        public string WelcomeMessage { get; set; }
        public IEnumerable<HomeGroupLinkModel> QuickLinks { get; set; }

    }
}