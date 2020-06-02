namespace Nato.Cms.Domain.Models.BackgroundTasks
{
    /// <summary>
    /// Entity to store details about a <see cref="User"/>'s checked out <see cref="Document"/>s.
    /// </summary>
    public class DeleteUserDocumentCheckedOutRecord : DataStoreEntityBase
    {
        /// <summary>
        /// Gets or sets the DeleteUserBackgroundTask identifier.
        /// </summary>
        public int DeleteUserBackgroundTaskId { get; set; }

        /// <summary>
        /// Gets or sets the background task that this record is associated with.
        /// </summary>
        public virtual DeleteUserBackgroundTask DeleteUserBackgroundTask { get; set; }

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
