using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nato.Cms.Models.Domain.Enums
{
    /// <summary>
    /// Enum resembling the different types of reviewers
    /// </summary>
    public enum DgwymReviewerType
    {

        Originator = 0,

        [Display(Name = "Action Officer")]
        ActionOfficer = 1,

        [Display(Name = "Staff Assistant")]
        StaffAssistant = 2,

        Contributer = 3,

        [Display("Group Secretary")]
        GroupSecretary = 4,

        [Display("Branch Head")]
        BranchHead = 5,

        [Display("C3B Secretary")]
        C3BSecretary = 6,

        [Display("Group Chairman")]
        GroupChairman = 7,

        [Display("Deputy Director")]
        DeputyDirector = 8,

        [Display("National Co Vice Chairman")]
        NationalCoViceChairman = 9,

        Director = 10,

        [Display("iHub Publishing")]
        IHubPublishing = 11
    }
}
