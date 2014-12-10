using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Models
{
    public class VotingIndexViewModel
    {
        public int GroupId { get; set; }
        public string GroupName { get; set; }
        public Account.Roles Role { get; set; }
    }
}