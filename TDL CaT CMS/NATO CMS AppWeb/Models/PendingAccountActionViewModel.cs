using Nato.Cms.Models.Domain;
using System.ComponentModel.DataAnnotations;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.App.Web.Models
{
    public class PendingAccountActionViewModel
    {
        /// <summary>
        /// Possible actions to perform on a pending account.
        /// </summary>
        public enum PendingAction
        {
            Approve,
            Activate
        }

        /// <summary>
        /// The ID of the account the action is being performed on.
        /// </summary>
        [Required]
        public int AccountId { get; set; }

        /// <summary>
        /// The role selected by the HoD or group manager for the pending account to have.
        /// </summary>
        [Required]
        public Role ActualRole { get; set; }

        /// <summary>
        /// The action to perform on the account.
        /// </summary>
        [Required]
        public PendingAction Action { get; set; }
    }
}