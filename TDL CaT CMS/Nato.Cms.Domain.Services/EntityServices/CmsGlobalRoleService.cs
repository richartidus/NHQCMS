using System;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.Domain.Services.EntityServices
{
    /// <summary>
    /// Service for interaction with <see cref="CmsGlobalRole"/> entities.
    /// </summary>
    public class CmsGlobalRoleService : BaseDbEntityService<CmsGlobalRole>, ICmsGlobalRoleService
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CmsGlobalRoleService"/> class.
        /// </summary>
        /// <param name="unitOfWork">The pipeline to the database.</param>
        public CmsGlobalRoleService(UnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        /// <summary>
        /// Assigns the given <see cref="User"/> to the given <see cref="GlobalRole"/>
        /// </summary>
        /// <param name="user">The <see cref="User"/> to assign to the <see cref="CmsGlobalRole"/>.</param>
        /// <param name="role">The role to assign the user to.</param>
        /// <param name="newIHubPublisher">Optional bool to set if the role being assigned is iHub publishing, true if the user is a new iHub publisher, false if the user is replacing the iHub publisher (In cases of where there is only 1 iHub publisher)</param>
        public void AssignNewGlobalRole(User user, GlobalRole role, bool newIHubPublisher = true)
        {
            if (user.IsNatoSupportStaff() == false)
            {
                throw new InvalidOperationException("The selected user is not a Support Staff User");
            }

            var roleToReassign = default(CmsGlobalRole);
            switch (role)
            {
                case GlobalRole.Director:
                    roleToReassign = GetCmsGlobalRoleByRole(GlobalRole.Director);
                    break;
                case GlobalRole.DeputyDirector:
                    roleToReassign = GetCmsGlobalRoleByRole(GlobalRole.DeputyDirector);
                    break;
                case GlobalRole.NationalCoViceChairman:
                    roleToReassign = GetCmsGlobalRoleByRole(GlobalRole.NationalCoViceChairman);
                    break;
                case GlobalRole.Dgims:
                    roleToReassign = GetCmsGlobalRoleByRole(GlobalRole.Dgims);
                    break;
                case GlobalRole.iHubPublishing:
                    if (newIHubPublisher == false)
                    {
                        roleToReassign = GetCmsGlobalRoleByRole(GlobalRole.iHubPublishing);
                    }

                    break;
            }

            // If GetCmsGlobalRoleByRole returns null, create new CmsGlboalRole
            if (roleToReassign == null)
            {
                roleToReassign = new CmsGlobalRole()
                {
                    Role = role,
                };
            }

            roleToReassign.User = user;
            Save(roleToReassign);
        }

        /// <summary>
        /// Gets and returns the <see cref="CmsGlobalRole"/> for the role provided.
        /// </summary>
        /// <param name="role">The role to get.</param>
        /// <returns>The <see cref="CmsGlobalRole"/>.</returns>
        private CmsGlobalRole GetCmsGlobalRoleByRole(GlobalRole role)
        {
            var returnResult = default(CmsGlobalRole);
            returnResult = GetAll()
                    .SingleOrDefault(globalRole => globalRole.Role == role);

            return returnResult;
        }
    }
}
