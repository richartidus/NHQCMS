using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Enums.DeleteUser;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// The Request object with details of all the <see cref="ImsDocument"/>s where the <see cref="User"/> is the <see cref="ImsDocument.OriginatingUser"/>.
    /// </summary>
    public class DeleteUserDocumentOriginatorRequest : BaseDeleteUserRequest
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentOriginatorRequest"/> class.
        /// </summary>
        public DeleteUserDocumentOriginatorRequest()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="ImsDocument"/>s where the <see cref="User"/> is the <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        public IEnumerable<ImsDocument> OriginatorsDocuments { get; set; }

        /// <summary>
        /// Gets the <see cref="DeleteUserCheckType"/> of the request.
        /// </summary>
        public override DeleteUserCheckType CheckType => DeleteUserCheckType.DocumentOriginatorCheck;

        /// <summary>
        /// Gets a value indicating whether an action is required.
        /// </summary>
        public override bool IsValid
        {
            get
            {
                return OriginatorsDocuments == null ||
                    OriginatorsDocuments.Count() == 0;
            }
        }
    }
}
