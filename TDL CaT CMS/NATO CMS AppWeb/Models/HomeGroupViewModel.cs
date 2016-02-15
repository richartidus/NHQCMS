using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    public class HomeGroupViewModel
    {
        public HomeGroupViewModel()
        {
            QuickLinks = new List<HomeGroupLinkViewModel>();
        }

        public MyCollaborationViewModel CollaborationsViewModel { get; set; }

        public int Id { get; set; }

        public int? GroupId { get; set; }

        public string GroupName { get; set; }

        [Display(Name = "Message Header")]
        public string WelcomeMessageHeader { get; set; }

        [Display(Name = "Message Body")]
        public string WelcomeMessage { get; set; }

        [Display(Name = "Quick Links")]
        [ForeignKey("id")]
        public virtual ICollection<HomeGroupLinkViewModel> QuickLinks { get; set; }

        public bool IsCapabilityTeam { get; set; }

        /// <summary>
        /// Create a domain model and return it
        /// </summary>
        /// <returns>Domain HomeGroupModel</returns>
        public HomeGroupModel ConvertToDomainModel()
        {
            var domainModel = new HomeGroupModel(Id)
            {
                GroupId = GroupId, 
                WelcomeMessage = WelcomeMessage, 
                WelcomeMessageHeader = WelcomeMessageHeader
            };

            foreach (var link in QuickLinks)
            {
                domainModel.QuickLinks.Add(
                    new HomeGroupLinkModel(link.Id)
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
