namespace Nato.Cms.Domain.Models.Enums
{
    /// <summary>
    /// Enum for the different publishing states an <see cref="ImsDocument"/> can be in.
    /// </summary>
    public enum DocumentPublishState
    {
        /// <summary>
        /// For when the document is in draft.
        /// </summary>
        Unpublished = 0,

        /// <summary>
        /// For when the document is published but awaiting the end of the Comment Period / Silence Procedure.
        /// </summary>
        PublishedForComments = 1,

        /// <summary>
        /// For when the document is finally published (After the Comment Period / Silence Procedure).
        /// </summary>
        Published = 2,

        /// <summary>
        /// For when the document has been approved and the Comment Period / Silence Procedure has reached its end date / been closed.
        /// </summary>
        AwaitingPublishing = 3
    }
}
