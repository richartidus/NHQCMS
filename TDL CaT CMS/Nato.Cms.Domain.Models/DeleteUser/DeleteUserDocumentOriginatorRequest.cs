using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.DeleteUser.Enums;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// The Request object with details of all the <see cref="ImsDocument"/>s where the <see cref="User"/> is the <see cref="ImsDocument.OriginatingUser"/>.
    /// </summary>
    public class DeleteUserDocumentOriginatorRequest : IDeleteUserRequest
    {
        /// <summary>
        /// Gets or sets the <see cref="ImsDocument"/>s where the <see cref="User"/> is the <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        public IEnumerable<ImsDocument> OriginatorsDocuments { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/>.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets a value indicating whether an action is required.
        /// </summary>
        public bool CanBeDeleted
        {
            get
            {
                return OriginatorsDocuments == null ||
                    OriginatorsDocuments.Count() == 0;
            }
        }

        /// <summary>
        /// Gets the delete user request type.
        /// </summary>
        public DeleteUserRequestType RequestType => DeleteUserRequestType.DocumentOriginator;
    }
}
