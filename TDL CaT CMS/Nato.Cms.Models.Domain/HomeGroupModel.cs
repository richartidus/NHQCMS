using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Models.Domain
{
    public class HomeGroupModel : DataStoreEntityBase<int>
    {
        public int GroupId { get; set; }
        public string WelcomeMessageHeader { get; set; }

        [AllowHtml]
        public string WelcomeMessage { get; set; }
        public List<HomeGroupLinkModel> QuickLinks { get; set; }

        public HomeGroupModel()
        {
            QuickLinks = new List<HomeGroupLinkModel>();
        }
    }
}