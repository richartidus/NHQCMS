using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// Possible account statuses.
    /// </summary>
    public enum AccountStatus
    {
        /// <summary>
        /// Account is awaiting Head of Delegation approval.
        /// </summary>
        [Display(Name = "Awaiting Head of Delegation Approval")]
        AwaitingApproval = 0,

        /// <summary>
        /// Account is awaiting Group Manager activation.
        /// </summary>
        [Display(Name = "Awaiting Group Manager Activation")]
        AwaitingActivation = 1,

        /// <summary>
        /// Account is activated.
        /// </summary>
        [Display(Name = "Activated")]
        Activated = 2
    }
}
