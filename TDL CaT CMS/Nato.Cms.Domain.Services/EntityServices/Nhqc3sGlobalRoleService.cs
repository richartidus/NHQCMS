using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interaction with <see cref="Nhqc3sGlobalRole"/> entities.
    /// </summary>
    public class Nhqc3sGlobalRoleService : BaseDbEntityService<Nhqc3sGlobalRole>, INhqc3sGlobalRoleService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sGlobalRoleService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        public Nhqc3sGlobalRoleService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Assigns the given <see cref="User"/> to the given <see cref="GlobalRole"/>
        /// </summary>
        /// <param name="user">The <see cref="User"/> to assign to the <see cref="Nhqc3sGlobalRole"/>.</param>
        /// <param name="role">The role to assign the user to.</param>
        /// <param name="newIHubPublisher">Optional bool to set if the role being assigned is iHub publishing, true if the user is a new iHub publisher, false if the user is replacing the iHub publisher (In cases of where there is only 1 iHub publisher)</param>
        public void AssignNewGlobalRole(User user, GlobalRole role, bool newIHubPublisher = true)
        {
            user.EnsureNotNull(nameof(user));

            if (user.IsNatoSupportStaff() == false)
            {
                throw new InvalidUserAssignedException("The user is not eligible to be a global role holder", nameof(user));
            }

            var roleToReassign = default(Nhqc3sGlobalRole);
            switch (role)
            {
                case GlobalRole.Director:
                case GlobalRole.DeputyDirector:
                case GlobalRole.NationalCoViceChairman:
                case GlobalRole.Dgims:
                    roleToReassign = GetNhqc3sGlobalRoleByRole(role);
                    break;
                case GlobalRole.iHubPublishing:
                    if (newIHubPublisher == false)
                    {
                        roleToReassign = GetNhqc3sGlobalRoleByRole(GlobalRole.iHubPublishing);
                    }

                    break;
            }

            // If GetNhqc3sGlobalRoleByRole returns null, create new CmsGlboalRole
            if (roleToReassign == null)
            {
                roleToReassign = new Nhqc3sGlobalRole()
                {
                    Role = role,
                };
            }

            roleToReassign.User = user;
            Save(roleToReassign);
        }

        /// <summary>
        /// Gets and returns the <see cref="Nhqc3sGlobalRole"/> for the role provided.
        /// </summary>
        /// <param name="role">The role to get.</param>
        /// <returns>The <see cref="Nhqc3sGlobalRole"/>.</returns>
        private Nhqc3sGlobalRole GetNhqc3sGlobalRoleByRole(GlobalRole role)
        {
            var returnResult = default(Nhqc3sGlobalRole);
            returnResult = GetAll()
                    .SingleOrDefault(globalRole => globalRole.Role == role);

            return returnResult;
        }
    }
}
