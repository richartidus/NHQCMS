using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Nato.Cms.Models.Domain;
using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Models.Domain
{
    public class HomeGroupModel : DataStoreEntityBase<int>
    {

        public int? GroupId { get; private set; }
        public virtual Group Group{ get; set; }
        
        [Display(Name = "Message Header")]
        public string WelcomeMessageHeader { get; set; }

       [Display(Name = "Message Body")]
        public string WelcomeMessage { get; set; }

        [Display(Name= "Quick Links")]
        public virtual List<HomeGroupLinkModel> QuickLinks { get; set; }

        public HomeGroupModel()
        {
            QuickLinks = new List<HomeGroupLinkModel>();
        }
    }
}