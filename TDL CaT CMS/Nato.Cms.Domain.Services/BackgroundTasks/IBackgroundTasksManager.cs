using Nato.Cms.Domain.Models;

namespace Nato.Cms.Domain.Services.BackgroundTasks
{
    /// <summary>
    /// Manages actions on background tasks.
    /// </summary>
    public interface IBackgroundTasksManager
    {
        /// <summary>
        /// Manages background tasks related to checking in documents.
        /// </summary>
        /// <param name="user">The <see cref="User"/> who is checking in the document</param>
        /// <param name="document">The <see cref="Document"/> being checked in</param>
        void ManageTasksForDocumentCheckIn(User user, Document document);

        /// <summary>
        /// Manages background tasks related to checking out documents.
        /// </summary>
        /// <param name="user">The <see cref="User"/> who is checking in the document</param>
        /// <param name="document">The <see cref="Document"/> being checked in</param>
        void ManageTasksForDocumentCheckOut(User user, Document document);
    }
}
