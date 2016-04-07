using System;
using System.Collections.Generic;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;

namespace Nato.Cms.Domain.Workflows.AccessRequests
{
    /// <summary>
    /// Builds a list of <see cref="Role"/> allowed for an <see cref="IAccessRequest"/>.
    /// </summary>
    public class AllowedRolesBuilder
    {
        /// <summary>
        /// The access request to get roles for.
        /// </summary>
        private IAccessRequest _accessRequest;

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

            var allowedRoles = new List<Role>();

            switch (_accessRequest.Status)
            {
                case User.Statuses.Industry:
                case User.Statuses.National:
                    allowedRoles.Add(Role.NatoHeadOfDelegation);
                    break;
                case null:
                    break;
                default:
                    throw new NotImplementedException($"{_accessRequest.Status} not implemented.");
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