using Nato.Cms.App.Web.Models;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class HomeGroupViewModel
    {
        public int? GroupId { get;  set; }

        [Display(Name = "Message Header")]
        public string WelcomeMessageHeader { get; set; }

        [Display(Name = "Message Body")]
        public string WelcomeMessage { get; set; }

        [Display(Name = "Quick Links")]
        public virtual List<HomeGroupLinkViewModel> QuickLinks { get; set; }

        public HomeGroupViewModel()
        {
            QuickLinks = new List<HomeGroupLinkViewModel>();
        }

        /// <summary>
        /// Create a domain model and return it
        /// </summary>
        /// <returns>Domain HomeGroupModel</returns>
        public HomeGroupModel ConvertToDomainModel()
        {
            var domainModel = new HomeGroupModel()
            {
                GroupId = this.GroupId,
                WelcomeMessage = this.WelcomeMessage,
                WelcomeMessageHeader = this.WelcomeMessageHeader
            };

            foreach (var link in this.QuickLinks)
            {
                domainModel.QuickLinks.Add(new HomeGroupLinkModel()
                {
                    Id = link.Id,
                    RedirectLink = link.RedirectLink,
                    DisplayText = link.DisplayText
                });
            }

            return domainModel;
        }
    }
}