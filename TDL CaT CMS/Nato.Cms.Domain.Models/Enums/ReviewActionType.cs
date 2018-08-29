using System.ComponentModel.DataAnnotations;
using Nato.Cms.Domain.Models.Enums.EnumStrings;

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
        [Display(Name = ReviewActionTypeStrings.SendToNextReviewer)]
        SendToNextReviewer = 0,

        /// <summary>
        /// For when the Rejectee chooses to start the review sequence from a selected reviewer.
        /// </summary>
        [Display(Name = ReviewActionTypeStrings.StartReviewSequenceFromSelectedReviewer)]
        StartReviewSequenceFromSelectedReviewer = 1,

        /// <summary>
        /// For when the Rejectee chooses to send the review back to the Rejector.
        /// </summary>
        [Display(Name = ReviewActionTypeStrings.SendToRejector)]
        SendToRejector = 2
    }
}
