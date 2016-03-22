using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Ninject;
using Nato.Cms.Models.Domain;
using System.Linq;
using System;
using Nato.Cms.Common.Logging;

namespace Nato.Cms.App.Web.Filters.Authorization
{
    /// <summary>
    /// Authorize attribute to require the current user be a member of the collaboration.
    /// </summary>
    public class RequireUserInCollaborationAttribute : Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="RequireUserInCollaborationAttribute"/> class.
        /// </summary>
        /// <param name="collaborationProperty">The Id of the collaboration that the user is required to be a member of.</param>
        public RequireUserInCollaborationAttribute(string collaborationProperty)
        {
            CollaborationProperty = collaborationProperty;
        }

        /// <summary>
        /// Gets or sets the property of the collaboration id that the user is required to be a member of.
        /// </summary>
        public string CollaborationProperty { get; set; }
    }
}
