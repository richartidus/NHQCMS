using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// Enum resembling the different types of reviewers
    /// </summary>
    public enum DgwmReviewerType
    {
        Originator = 0,

        [Display(Name = "Action Officer")]
        ActionOfficer = 1,

        [Display(Name = "Staff Assistant")]
        StaffAssistant = 2,

        Contributor = 3,

        [Display(Name = "Group Secretary")]
        GroupSecretary = 4,

        [Display(Name = "Branch Head")]
        BranchHead = 5,

        [Display(Name = "C3B Secretary")]
        C3BSecretary = 6,

        [Display(Name = "Group Chairman")]
        GroupChairman = 7,

        [Display(Name = "Deputy Director")]
        DeputyDirector = 8,

        [Display(Name = "National Co Vice Chairman")]
        NationalCoViceChairman = 9,

        Director = 10,

        [Display(Name = "iHub Publishing")]
        IHubPublishing = 11,

        DGIMS = 12
    }
}
