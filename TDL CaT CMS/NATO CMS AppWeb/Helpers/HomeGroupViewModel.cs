using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Helpers
{
    public class HomeGroupViewModel
    {
        public int? GroupId { get; private set; }

        [Display(Name = "Message Header")]
        public string WelcomeMessageHeader { get; set; }

        [Display(Name = "Message Body")]
        public string WelcomeMessage { get; set; }

        [Display(Name = "Quick Links")]
        public virtual List<HomeGroupLinkModel> QuickLinks { get; set; }

        public HomeGroupViewModel()
        {
            QuickLinks = new List<HomeGroupLinkModel>();
        }
    }
}