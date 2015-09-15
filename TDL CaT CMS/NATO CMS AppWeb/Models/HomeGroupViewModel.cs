using Nato.Cms.App.Web.Models;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models
{
    public class HomeGroupViewModel
    {

        public int Id { get; set; }
        public int? GroupId { get;  set; }
        public string GroupName { get; set; }

        [Display(Name = "Message Header")]
        public string WelcomeMessageHeader { get; set; }

        [Display(Name = "Message Body")]
        public string WelcomeMessage { get; set; }

        [Display(Name = "Quick Links")]
        [ForeignKey("id")]
        public virtual ICollection<HomeGroupLinkViewModel> QuickLinks { get; set; }

        /// <summary>
        /// View model for displaying action items on the home screen
        /// </summary>
        public ActionItemListViewModel ActionItems { get; set; }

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
            var domainModel = new HomeGroupModel(Id)
            {
                GroupId = this.GroupId,
                WelcomeMessage = this.WelcomeMessage,
                WelcomeMessageHeader = this.WelcomeMessageHeader
            };

            foreach (var link in this.QuickLinks)
            {
                domainModel.QuickLinks.Add(new HomeGroupLinkModel(link.Id)
                {
                    RedirectLink = link.RedirectLink,
                    DisplayText = link.DisplayText,
                    HomeGroupModelID = Id,
                });
            }

            return domainModel;
        }
    }
}