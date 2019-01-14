using System.Collections.Generic;
using System.Linq;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// The request object with the details of all the <see cref="Document"/>s that the <see cref="User"/> has checked out to them.
    /// </summary>
    public class DeleteUserDocumentCheckedOutRequest : BaseDeleteUserRequest
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentCheckedOutRequest"/> class.
        /// </summary>
        public DeleteUserDocumentCheckedOutRequest()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="Document"/>(s) that the <see cref="User"/> has checked out to them.
        /// </summary>
        public IEnumerable<Document> CheckedOutDocuments { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="User"/> is valid to be deleted in the context of having <see cref="Document"/>(s) checked out to them.
        /// </summary>
        public override bool CanBeDeleted
        {
            get
            {
                return CheckedOutDocuments == null ||
                    CheckedOutDocuments.Count() == 0;
            }
        }
    }
}
