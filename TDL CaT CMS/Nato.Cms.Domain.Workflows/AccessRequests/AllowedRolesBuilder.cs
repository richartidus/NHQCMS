using System.Collections.Generic;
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
            return new List<Role>();
        }
    }
}