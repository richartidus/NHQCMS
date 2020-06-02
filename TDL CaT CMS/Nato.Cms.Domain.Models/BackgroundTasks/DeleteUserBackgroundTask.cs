using Nato.Cms.Domain.Models.Enums;
using System.Collections.Generic;

namespace Nato.Cms.Domain.Models.BackgroundTasks
{
    /// <summary>
    /// Entity to store details about a background task.
    /// </summary>
    public class DeleteUserBackgroundTask : DataStoreEntityBase
    {
        /// <summary>
        /// Gets or sets the Owner identifier.
        /// </summary>
        public int OwnerId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="User"/> that the task is running for.
        /// </summary>
        public virtual User Owner { get; set; }

        /// <summary>
        /// Gets or sets the UserPendingDeletion identifier.
        /// </summary>
        public int UserPendingDeletionId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="User"/> that the task is running against.
        /// </summary>
        public virtual User UserPendingDeletion { get; set; }

        /// <summary>
        /// Gets or sets the Working Entity for the <see cref="User"/>.
        /// </summary>
        public BackgroundTaskState BackgroundTaskState { get; set; }

        /// <summary>
        /// Gets or sets the Working Entity for the <see cref="User"/>.
        /// </summary>
        public virtual ICollection<DeleteUserDocumentCheckedOutRecord> CheckedOutDocuments { get; set; } = new List<DeleteUserDocumentCheckedOutRecord>();
    }
}
