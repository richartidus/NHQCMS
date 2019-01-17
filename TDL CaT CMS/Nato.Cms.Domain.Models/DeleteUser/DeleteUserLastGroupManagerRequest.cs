using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// The Request object with details of all the <see cref="Group"/>(s) where the <see cref="User"/> is the last <see cref="AccountRole.GroupManager"/> of.
    /// </summary>
    public class DeleteUserLastGroupManagerRequest : BaseDeleteUserRequest
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserLastGroupManagerRequest"/> class.
        /// </summary>
        public DeleteUserLastGroupManagerRequest()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="Group"/>s where the <see cref="User"/> is the last <see cref="AccountRole.GroupManager"/>.
        /// </summary>
        public IEnumerable<Group> Groups { get; set; }

        /// <summary>
        /// Gets a value indicating whether an action is required.
        /// </summary>
        public override bool CanBeDeleted
        {
            get
            {
                return Groups == null
                    || Groups.Count() == 0;
            }
        }
    }
}
