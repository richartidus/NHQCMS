using System.Collections.Generic;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.BackgroundTasks
{
    /// <summary>
    /// Entity to store details about a background task.
    /// </summary>
    public class UserBackgroundTask : DataStoreEntityBase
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
        /// Gets or sets the UserAwaitingTask identifier.
        /// </summary>
        public int UserAwaitingTaskId { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="User"/> that the task is running against.
        /// </summary>
        public virtual User UserAwaitingTask { get; set; }

        /// <summary>
        /// Gets or sets the Working Entity for the <see cref="User"/>.
        /// </summary>
        public BackgroundTaskState BackgroundTaskState { get; set; }

        /// <summary>
        /// Gets or sets the Working Entity for the <see cref="User"/>.
        /// </summary>
        public virtual ICollection<UserDocumentCheckedOutRecord> CheckedOutDocuments { get; set; } = new List<UserDocumentCheckedOutRecord>().FindAll(r => r.Archived == false);
    }
}
