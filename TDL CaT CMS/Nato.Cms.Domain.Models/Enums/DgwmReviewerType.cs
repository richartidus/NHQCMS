using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// Enum resembling the different types of reviewers
    /// </summary>
    public enum DgwmReviewerType
    {
        /// <summary>
        /// The Originator DGWM Reviewer type.
        /// </summary>
        [Display(Name = "Originator")]
        Originator = 0,

        /// <summary>
        /// The Action Officer DGWM Reviewer type.
        /// </summary>
        [Display(Name = "Action Officer")]
        ActionOfficer = 1,

        /// <summary>
        /// The Staff Assistant DGWM Reviewer type.
        /// </summary>
        [Display(Name = "Staff Assistant")]
        StaffAssistant = 2,

        /// <summary>
        /// The Contributer DGWM Reviewer type.
        /// </summary>
        [Display(Name = "Contributor")]
        Contributor = 3,

        /// <summary>
        /// The Group Secretary DGWM Reviewer type.
        /// </summary>
        [Display(Name = "Group Secretary")]
        GroupSecretary = 4,

        /// <summary>
        /// The Branch Head DGWM Reviewer type.
        /// </summary>
        [Display(Name = "Branch Head")]
        BranchHead = 5,

        /// <summary>
        /// The C3B Secretary DGWM Reviewer type.
        /// </summary>
        [Display(Name = "C3B Secretary")]
        C3BSecretary = 6,

        /// <summary>
        /// The Group Chairman DGWM Reviewer type.
        /// </summary>
        [Display(Name = "Group Chairman")]
        GroupChairman = 7,

        /// <summary>
        /// The Deputy Director DGWM Reviewer type.
        /// </summary>
        [Display(Name = "Deputy Director")]
        DeputyDirector = 8,

        /// <summary>
        /// The National Co-Vice Chairman DGWM Reviewer type.
        /// </summary>
        [Display(Name = "National Co Vice Chairman")]
        NationalCoViceChairman = 9,

        /// <summary>
        /// The Director DGWM Reviewer type.
        /// </summary>
        [Display(Name = "Director")]
        Director = 10,

        /// <summary>
        /// The IHub Publishing DGWM Reviewer type.
        /// </summary>
        [Display(Name = "iHub Publishing")]
        IHubPublishing = 11,

        /// <summary>
        /// The DGIMS DGWM Reviewer type.
        /// </summary>
        [Display(Name = "DGIMS")]
        Dgims = 12
    }
}
