using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Workflows.AccessRequests.Workflows;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Builds a list of <see cref="Role"/> allowed for an <see cref="IAccessRequest"/>.
    /// </summary>
    public class AllowedRolesBuilder
    {
        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// The access request to get roles for.
        /// </summary>
        private IAccessRequest _accessRequest;

        /// <summary>
        /// Initializes a new instance of the <see cref="AllowedRolesBuilder"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        public AllowedRolesBuilder(UnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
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
                    allowedRoles = AccessRequestNationalWorkflow.GetAvailableRoles(_unitOfWork, _accessRequest);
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
        /// Gets roles for access requests where <see cref="IAccessRequest.Status"/> is NATO.
        /// </summary>
        /// <returns>Allowed roles for the access request.</returns>
        private IEnumerable<Role> GetNatoRoles()
        {
            IEnumerable<Role> allowedRoles = new List<Role>();

            if (_accessRequest.OrganisationId.HasValue)
            {
                if (_accessRequest.OrganisationId == (int)NatoOrganisations.NHQC3S)
                {
                    allowedRoles = GetNhqc3sRoles();
                }
                else
                {
                    // Try to retrieve the NATO Agency
                    var organisation = GetNatoAgency(_accessRequest.OrganisationId.Value);
                    if (organisation != null)
                    {
                        allowedRoles = AccessRequestNatoAgencyWorkflow.GetAvailableRoles();
                    }
                    else
                    {
                        // If no Agency exists, the request is for a NATO Body.
                        allowedRoles = AccessRequestNatoBodyWorkflow.GetAvailableRoles(_unitOfWork, _accessRequest);
                    }
                }
            }

            return allowedRoles;
        }

        /// <summary>
        /// Retrieve the <see cref="NatoAgency"/>, using the unique identifier provided.
        /// </summary>
        /// <param name="organisationId">Id of the organisation to retrieve.</param>
        /// <returns><see cref="NatoAgency"/> of the unique identifier provided, or null if it does not exist.</returns>
        private NatoAgency GetNatoAgency(int organisationId)
        {
            return _unitOfWork
                .GetRepository<NatoAgency>()
                .Get()
                .SingleOrDefault(agency => agency.Id == organisationId);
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
                var targetSupportStaffTeam = _unitOfWork.GetRepository<SupportStaff>().Get(_accessRequest.AssociatedBodyId.Value);
                var targetGroup = _unitOfWork.GetRepository<Group>().GetBySupportStaff(targetSupportStaffTeam);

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