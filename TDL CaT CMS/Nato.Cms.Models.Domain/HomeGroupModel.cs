using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.Models.Domain
{
    public class HomeGroupModel : DataStoreEntityBase<HomeGroupModel,int>
    {
        public string GroupName { get; set; }
        public string WelcomeMessageHeader { get; set; }
        public string WelcomeMessage { get; set; }
        public List<HomeGroupLinkModel> QuickLinks { get; set; }

    }
}