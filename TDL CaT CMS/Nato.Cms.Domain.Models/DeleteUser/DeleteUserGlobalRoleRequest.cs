using System.Collections.Generic;
using Nato.Cms.Domain.Models.DeleteUser.Enums;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// The request object with details of the <see cref="Nhqc3sGlobalRole"/>s the <see cref="User"/> has.
    /// </summary>
    public class DeleteUserGlobalRoleRequest : IDeleteUserRequest
    {
        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="User"/> being deleted is a <see cref="GlobalRole.Director"/>.
        /// </summary>
        public bool IsDirector { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="User"/> being deleted is a <see cref="GlobalRole.DeputyDirector"/>.
        /// </summary>
        public bool IsDeputyDirector { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="User"/> being deleted is a <see cref="GlobalRole.NationalCoViceChairman"/>.
        /// </summary>
        public bool IsNationalCoViceChairman { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="User"/> being deleted is a <see cref="GlobalRole.Dgims"/>.
        /// </summary>
        public bool IsDgims { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the <see cref="User"/> being deleted is the last member of <see cref="GlobalRole.iHubPublishing"/>.
        /// </summary>
        public bool IsLastiHubPublishingMember { get; set; }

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
                var rulesToValidate = new List<bool>()
                {
                    IsDirector == false,
                    IsDeputyDirector == false,
                    IsNationalCoViceChairman == false,
                    IsDgims == false,
                    IsLastiHubPublishingMember == false
                };

                return rulesToValidate.TrueForAll(rule => rule);
            }
        }

        /// <summary>
        /// Gets the delete user request type.
        /// </summary>
        public DeleteUserRequestType RequestType => DeleteUserRequestType.GlobalRole;
    }
}
