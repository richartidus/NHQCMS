namespace Nato.Cms.Domain.Models.Enums.EnumStrings
{
    /// <summary>
    /// Static class to store string constants of the review action types.
    /// </summary>
    public static class ReviewActionTypeStrings
    {
        /// <summary>
        /// Constant string for the option of sending the review to the next reviewer.
        /// </summary>
        public const string SendToNextReviewer = "Send to next reviewer";

        /// <summary>
        /// Constant string for the option of continueing the review process from a selected reviewer.
        /// </summary>
        public const string StartReviewSequenceFromSelectedReviewer = "Continue review process from selected reviewer";

        /// <summary>
        /// Constant string for the option of sending the review back to the rejector.
        /// </summary>
        public const string SendToRejector = "Send back to rejector";
    }
}
