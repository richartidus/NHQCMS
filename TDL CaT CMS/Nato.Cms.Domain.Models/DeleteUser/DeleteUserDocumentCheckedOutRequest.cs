using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.BackgroundTasks;
using Nato.Cms.Domain.Models.DeleteUser.Enums;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// The request object with the details of all the <see cref="Document"/>s that the <see cref="User"/> has checked out to them.
    /// </summary>
    public class DeleteUserDocumentCheckedOutRequest : IDeleteUserRequest
    {
        /// <summary>
        /// Gets or sets the <see cref="Document"/>(s) that the <see cref="User"/> has checked out to them.
        /// </summary>
        public IEnumerable<Document> CheckedOutDocuments { get; set; }

        /// <summary>
        /// Gets or sets the <see cref="Document"/>(s) that the <see cref="User"/> has checked out to them.
        /// </summary>
        public UserBackgroundTask UserBackgroundTask { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/>.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="User"/> is valid to be deleted in the context of having <see cref="Document"/>(s) checked out to them.
        /// </summary>
        public bool CanBeDeleted
        {
            get
            {
                return UserBackgroundTask.CheckedOutDocuments.Where(d => d.Archived == false) == null ||
                    UserBackgroundTask.CheckedOutDocuments.Where(d => d.Archived == false).Count() == 0;
            }
        }

        ///// <summary>
        ///// Gets or sets the Id of the <see cref="User"/>.
        ///// </summary>
        //public BackgroundTaskState BackgroundTaskState { get; set; }

        ///// <summary>
        ///// Gets or sets the Id of the <see cref="User"/>.
        ///// </summary>
        //public User BackgroundTaskInitiatingUser { get; set; }

        /// <summary>
        /// Gets the delete user request type.
        /// </summary>
        public DeleteUserRequestType RequestType => DeleteUserRequestType.DocumentCheckedOut;
    }
}
