using System;
using System.Linq.Expressions;
using System.Net;
using System.Web.Mvc;
using Microsoft.SharePoint.Client;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.SharePoint;
using Group = Nato.Cms.Models.Domain.Group;
using Nato.Cms.Models.Domain.Extensions;
using System.Linq;
using Nato.Cms.Domain.Repositories.Extensions;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Base class from which other MVC controllers in the application can inherit from
    /// </summary>
    public abstract class CmsController : Controller
    {
        /// <summary>
        /// Service to write log messages with.
        /// </summary>
        protected readonly ILogger Logger;

        /// <summary>
        /// Membership service to use for working with ASP.NET users.
        /// </summary>
        protected readonly IMembershipService MembershipService;

        /// <summary>
        /// Service to use for checking permissions on an account.
        /// </summary>
        protected readonly PermissionChecker PermissionChecker;

        /// <summary>
        /// Membership service to use for working with ASP.NET profiles.
        /// </summary>
        protected readonly IProfileService ProfileService;

        /// <summary>
        /// Primary repository the controller uses
        /// </summary>
        protected readonly UnitOfWork UnitOfWork;

        /// <summary>
        /// Standard constructor
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Primary controller repository</param>
        /// <param name="membershipService">Membership service to use for working with ASP.NET users.</param>
        /// <param name="profileService">Membership service to use for working with ASP.NET profiles.</param>
        protected CmsController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IMembershipService membershipService,
            IProfileService profileService)
        {
            Logger = logger;
            UnitOfWork = unitOfWork;
            MembershipService = membershipService;
            ProfileService = profileService;
            PermissionChecker = new PermissionChecker(
                GetRepository<GlobalPermission>(),
                GetRepository<AccountPermission>());
        }

        /// <summary>
        /// Returns a repository for entity for specified Type
        /// </summary>
        /// <returns></returns>
        protected GenericRepository<T> GetRepository<T>()
            where T : DataStoreEntityBase
        {
            var repository = UnitOfWork.GetRepository<T>();
            return repository;
        }

        /// <summary>
        /// Get the currently logged in user.
        /// </summary>
        /// <returns>User containing the currently logged in users information, their CMS User model, and ASP.NET user object.</returns>
        protected Cms.Models.Domain.User GetCurrentUser()
        {
            var currentUserName = User.Identity.Name;
            var currentUser = GetRepository<Cms.Models.Domain.User>()
                .GetByUsername(currentUserName);
            return currentUser;
        }

        /// <summary>
        /// Gets a SharePoint context for the current user.
        /// </summary>
        /// <returns>SharePoint context for the current user.</returns>
        protected ClientContext GetSharePointContext()
        {
            var sharePointFactory = new SharePointContextFactory(GetSharePointCookie(), Logger);
            return sharePointFactory.GetSharePointContext();
        }

        /// <summary>
        /// Gets the users SharePoint cookie from their session.
        /// </summary>
        /// <returns>SharePoint auth cookie to use in requests to SharePoint.</returns>
        protected Cookie GetSharePointCookie()
        {
            return (Cookie)Session[SharePointHelper.COOKIE_SESSION_VARIABLE];
        }

        /// <summary>
        /// Logs an unhandled exception and adds an unknown error message to the model state.
        /// </summary>
        /// <param name="exception">The exception that was thrown.</param>
        protected void LogExceptionAndAddToModelStateError(Exception exception)
        {
            var errorId = Logger.LogUnhandledException(exception);
            ModelState.AddModelError(
                string.Empty,
                "An unknown error occurred. If problems persist contact system support. Error reference: " + errorId);
        }

        /// <summary>
        /// Checks if a user has a permission within the passed group.
        /// </summary>
        /// <param name="user">The user that needs the permission.</param>
        /// <param name="group">The group the user needs the permission within.</param>
        /// <param name="permission">The permission to check for.</param>
        /// <returns>True if the users group account has the permission, false otherwise.</returns>
        /// <exception cref="GroupAccountNotFoundException">Thrown if the user doesn't have an account for the passed group.</exception>
        protected bool UserHasGroupPermission(Cms.Models.Domain.User user, Group group, Permission permission)
        {
            var groupAccount = group.GetAccountForUser(user);
            return PermissionChecker.HasPermission(groupAccount, permission);
        }

        /// <summary>
        /// Add an error to the model state against the specified property
        /// </summary>
        /// <param name="property">Property with error</param>
        /// <param name="message">Validation message for property</param>
        protected void AddErrorToModelState<T>(Expression<Func<T, object>> property, string message)
        {
            var fieldName = GetFieldName(property);
            ModelState.AddModelError(fieldName, message);
        }

        /// <summary>
        /// Add an error to the model state against the specified property
        /// </summary>
        /// <param name="property">Property with error</param>
        /// <param name="message">Validation message for property</param>
        protected void AddErrorToModelState<T, TDataType>(Expression<Func<T, TDataType>> property, string message)
        {
            var fieldName = GetFieldName(property);
            ModelState.AddModelError(fieldName, message);
        }

        /// <summary>
        /// Gets the field name of a property.
        /// Taken from: http://stackoverflow.com/questions/14159200/how-to-get-a-string-representation-of-a-property-name-of-a-model-in-mvc3
        /// </summary>
        /// <typeparam name="TModel">The model containing the property to get the field name for.</typeparam>
        /// <typeparam name="TDataType">The data type of the property to get the name for.</typeparam>
        /// <param name="field">Expression of the property.</param>
        /// <returns>String representation of the fields name, otherwise null.</returns>
        private static string GetFieldName<TModel, TDataType>(Expression<Func<TModel, TDataType>> field)
        {
            var me = field.Body as MemberExpression;
            if (me != null)
            {
                return me.Member.Name;
            }

            return null;
        }

        /// <summary>
        /// Checks if the currently logged in user has a permission within the passed group.
        /// </summary>
        /// <param name="group">The group the user needs the permission within.</param>
        /// <param name="permission">The permission to check for.</param>
        /// <returns>True if the users group account has the permission, false otherwise.</returns>
        /// <exception cref="GroupAccountNotFoundException">Thrown if the user doesn't have an account for the passed group.</exception>
        protected bool CurrentUserHasGroupPermission(Group group, Permission permission)
        {
            return UserHasGroupPermission(GetCurrentUser(), group, permission);
        }

        /// <summary>
        /// Requires the current user to have a permission within a group.
        /// </summary>
        /// <param name="group">The group the user needs the permission within.</param>
        /// <param name="permission">The permission that the user must have.</param>
        /// <exception cref="GroupAccountNotFoundException">Thrown if the user doesn't have an account for the passed group.</exception>
        /// <exception cref="MissingPermissionException">Thrown if the user doesn't have the permission for the group.</exception>
        protected void RequireCurrentUserHasGroupPermission(Group group, Permission permission)
        {
            var groupAccount = group.GetAccountForUser(GetCurrentUser());
            PermissionChecker.RequirePermission(groupAccount, permission);
        }
    }
}
