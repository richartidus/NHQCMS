using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models
{
    public class VotingIndexViewModel
    {
        public int GroupId { get; set; }

        public string GroupName { get; set; }

        public Role Role { get; set; }
    }
}
