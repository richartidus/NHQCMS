using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Builds a list of <see cref="Role"/> allowed for an <see cref="IAccessRequest"/>.
    /// </summary>
    public class AllowedRolesBuilder
    {
        /// <summary>
        /// Repository to use for accessing <see cref="Group"/> models.
        /// </summary>
        private readonly GenericRepository<Group> _groupRepository;

        /// <summary>
        /// Repository to use for accessing <see cref="Nation"/> models.
        /// </summary>
        private readonly GenericRepository<Nation> _nationRepository;

        /// <summary>
        /// Repository to use for accessing <see cref="SupportStaff"/> models.
        /// </summary>
        private readonly GenericRepository<SupportStaff> _supportStaffRepository;

        /// <summary>
        /// The access request to get roles for.
        /// </summary>
        private IAccessRequest _accessRequest;

        /// <summary>
        /// Initializes a new instance of the <see cref="AllowedRolesBuilder"/> class.
        /// </summary>
        /// <param name="groupRepository">Repository to use for accessing <see cref="Group"/> models.</param>
        /// <param name="nationRepository">Repository to use for accessing <see cref="Nation"/> models.</param>
        /// <param name="supportStaffRepository">Repository to use for accessing <see cref="SupportStaff"/> models.</param>
        public AllowedRolesBuilder(
            GenericRepository<Group> groupRepository,
            GenericRepository<Nation> nationRepository,
            GenericRepository<SupportStaff> supportStaffRepository)
        {
            _groupRepository = groupRepository;
            _nationRepository = nationRepository;
            _supportStaffRepository = supportStaffRepository;
        }

        /// <summary>
        /// Sets the access request to use in the builder.
        /// </summary>
        /// <param name="accessRequest">The access request to get roles for.</param>
        /// <returns>The current builder object.</returns>
        public AllowedRolesBuilder SetAccessRequest(IAccessRequest accessRequest)
        {
            _accessRequest = accessRequest;
            return this;
        }

        /// <summary>
        /// Builds a list of allowed <see cref="Role"/> for the provided request.
        /// </summary>
        /// <returns>List of allowed roles for the request.</returns>
        public IEnumerable<Role> Build()
        {
            Validate();

            IEnumerable<Role> allowedRoles = new List<Role>();

            switch (_accessRequest.Status)
            {
                case Statuses.Industry:
                    allowedRoles = AccessRequestIndustryWorkflow.GetAvailableRoles();
                    break;
                case Statuses.National:
                    allowedRoles = GetNationalRoles();
                    break;
                case Statuses.NATO:
                    allowedRoles = GetNatoRoles();
                    break;
                case null:
                    break;
                default:
                    throw new NotImplementedException($"{_accessRequest.Status} not implemented.");
            }

            return allowedRoles;
        }

        /// <summary>
        /// Retrieve the <see cref="Statuses.National"/> roles available for the work flow.
        /// </summary>
        /// <returns>The roles available for the work flow.</returns>
        private IEnumerable<Role> GetNationalRoles()
        {
            IEnumerable<Role> allowedRoles = new List<Role>();
            if (_accessRequest.GroupId.HasValue)
            {
                var group = _groupRepository.Get(_accessRequest.GroupId.Value);
                var nation = _nationRepository.Get(_accessRequest.NationId);
                allowedRoles = AccessRequestNationalWorkflow.GetAvailableRoles(group, nation);
            }
            else
            {
                allowedRoles = new Role[] { };
            }

            return allowedRoles;
        }

        /// <summary>
        /// Gets roles for access requests where <see cref="IAccessRequest.Status"/> is NATO.
        /// </summary>
        /// <returns>Allowed roles for the access request.</returns>
        private IEnumerable<Role> GetNatoRoles()
        {
            IEnumerable<Role> allowedRoles = new[] { Role.NatoUser };

            if (_accessRequest.OrganisationId == (int)NatoOrganisations.NHQC3S)
            {
                allowedRoles = GetNhqc3sRoles();
            }

            return allowedRoles;
        }

        /// <summary>
        /// Gets roles for access requests where <see cref="IAccessRequest.Status"/> is NATO
        /// and <see cref="IAccessRequest.OrganisationId"/> is for NHQC3S.
        /// </summary>
        /// <returns>Allowed roles for the access request.</returns>
        private IEnumerable<Role> GetNhqc3sRoles()
        {
            IEnumerable<Role> allowedRoles = new List<Role>();

            if (_accessRequest.AssociatedBodyId.HasValue)
            {
                var targetSupportStaffTeam = _supportStaffRepository.Get(_accessRequest.AssociatedBodyId.Value);
                var targetGroup = _groupRepository.GetBySupportStaff(targetSupportStaffTeam);

                if (targetGroup.SupportStaffHasManager())
                {
                    allowedRoles = new[] { Role.GroupManager, Role.NatoUser };
                }
                else
                {
                    allowedRoles = new[] { Role.GroupManager };
                }
            }

            return allowedRoles;
        }

        /// <summary>
        /// Gets roles for access requests where <see cref="IAccessRequest.Status"/> is non-NATO.
        /// </summary>
        /// <returns>Allowed roles for the access request.</returns>
        private IEnumerable<Role> GetNonNatoRoles()
        {
            IEnumerable<Role> allowedRoles = new List<Role>();

            if (_accessRequest.GroupId.HasValue)
            {
                var targetGroup = _groupRepository.Get(_accessRequest.GroupId.Value);
                var targetNation = _nationRepository.Get(_accessRequest.NationId);

                if (targetGroup.GetDocumentOwnersWithActiveHods().Contains(targetNation))
                {
                    allowedRoles = new[] { Role.NatoHeadOfDelegation, Role.NatoUser };
                }
                else
                {
                    allowedRoles = new[] { Role.NatoHeadOfDelegation };
                }
            }

            return allowedRoles;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_accessRequest == null)
            {
                throw new BuilderException($"{nameof(SetAccessRequest)} not called or set to null.", nameof(_accessRequest));
            }
        }
    }
}