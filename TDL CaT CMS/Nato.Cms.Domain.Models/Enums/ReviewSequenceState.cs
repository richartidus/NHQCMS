namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// Enum for different review sequence states.
    /// </summary>
    public enum ReviewSequenceState
    {
        /// <summary>
        /// To progress the review in the default sequence.
        /// </summary>
        DefaultSequence = 0,

        /// <summary>
        /// To progress the review from a selected point of the Rejectee.
        /// </summary>
        ContinuingFromPoint = 1,

        /// <summary>
        /// To progress the review via the options "Choose sequence start" or "Send back to rejector".
        /// </summary>
        RejectedToPoint = 2,
    }
}
