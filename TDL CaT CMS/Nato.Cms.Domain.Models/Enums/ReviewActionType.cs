using System.ComponentModel.DataAnnotations;

namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// Enum for the different review actions that can be taken for a rejectee.
    /// </summary>
    public enum ReviewActionType
    {
        /// <summary>
        /// For when the Rejectee chooses to send to the next reviewer (Default option).
        /// </summary>
        [Display(Name = "Send to next reviewer")]
        SendToNextReviewer = 0,

        /// <summary>
        /// For when the Rejectee chooses to start the review sequence from a selected reviewer.
        /// </summary>
        [Display(Name = "Start review process from selected reviewer")]
        StartReviewSequenceFromSelectedReviewer = 1,

        /// <summary>
        /// For when the Rejectee chooses to send the review back to the Rejector.
        /// </summary>
        [Display(Name = "Send back to rejector")]
        SendToRejector = 3
    }
}
