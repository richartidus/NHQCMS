namespace Nato.Cms.Domain.Models.BackgroundTasks
{
    /// <summary>
    /// Entity to store details about a <see cref="User"/>'s checked out <see cref="Document"/>s.
    /// </summary>
    public class UserDocumentCheckedOutRecord : DataStoreEntityBase
    {
        /// <summary>
        /// Gets or sets the UserBackgroundTask identifier.
        /// </summary>
        public int UserBackgroundTaskId { get; set; }

        /// <summary>
        /// Gets or sets the background task that this record is associated with.
        /// </summary>
        public virtual UserBackgroundTask UserBackgroundTask { get; set; }

        /// <summary>
        /// Gets or sets the CheckedOutDocument identifier.
        /// </summary>
        public int CheckedOutDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the checked out <see cref="Document"/> that this record is associated with.
        /// </summary>
        public virtual Document CheckedOutDocument { get; set; }
    }
}
