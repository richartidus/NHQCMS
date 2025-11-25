using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Extensions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Domain.Services.UserService.Exceptions;
using Nato.Cms.Logging;
using Nato.Cms.SharePoint;
using System;
using System.Linq.Expressions;
using System.Net;
using System.Web.Mvc;
using CmsUser = Nato.Cms.Domain.Models.User;
using Group = Nato.Cms.Domain.Models.Group;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Base class from which other MVC controllers in the application can inherit from.
    /// </summary>
    [OutputCache(NoStore = true, Location = System.Web.UI.OutputCacheLocation.None)]
    public abstract class CmsController : Controller
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CmsController"/> class.
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Primary controller repository.</param>
        protected CmsController(
            ILogger logger,
            UnitOfWork unitOfWork)
        {
            Logger = logger;
            UnitOfWork = unitOfWork;
            PermissionChecker = new PermissionChecker(
                GetRepository<GlobalPermission>(),
                GetRepository<AccountPermission>());
        }

        /// <summary>
        /// Gets service to write log messages with.
        /// </summary>
        protected ILogger Logger { get; }

        /// <summary>
        /// Gets service to use for checking permissions on an account.
        /// </summary>
        protected PermissionChecker PermissionChecker { get; }

        /// <summary>
        /// Gets primary repository the controller uses.
        /// </summary>
        protected UnitOfWork UnitOfWork { get; }

        /// <summary>
        /// Returns a repository for entity for specified type.
        /// </summary>
        /// <typeparam name="T">Type of entity the repository is for.</typeparam>
        /// <returns>Repository for the specified type.</returns>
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
        protected CmsUser GetCurrentUser()
        {
            string currentUserName;
#if DEBUG
            currentUserName = Request.Cookies["User"]?.Value;
#else
            currentUserName = User.Identity.Name;
#endif

            var currentUser = GetRepository<CmsUser>()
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
        protected bool UserHasGroupPermission(CmsUser user, Group group, Permission permission)
        {
            var groupAccount = group.GetAccount(user);
            return PermissionChecker.HasPermission(groupAccount, permission);
        }

        /// <summary>
        /// Add an error to the model state against the specified property.
        /// </summary>
        /// <param name="property">Property with error.</param>
        /// <param name="message">Validation message for property.</param>
        /// <typeparam name="T">Type of view model containing the error.</typeparam>
        protected void AddErrorToModelState<T>(Expression<Func<T, object>> property, string message)
        {
            ModelState.AddModelError(nameof(property), message);
        }

        /// <summary>
        /// Add an error to the model state against the specified property.
        /// </summary>
        /// <param name="property">Property with error.</param>
        /// <param name="message">Validation message for property.</param>
        /// <typeparam name="T">Type of view model containing the error.</typeparam>
        /// <typeparam name="TDataType">Type of the property that has an error.</typeparam>
        protected void AddErrorToModelState<T, TDataType>(Expression<Func<T, TDataType>> property, string message)
        {
            var fieldName = GetFieldName(property);
            ModelState.AddModelError(fieldName, message);
        }

        /// <summary>
        /// Stores feedback for the user based on parameters.
        /// </summary>
        /// <param name="messageType">The type of message that will be displayed.</param>
        /// <param name="message">The message body.</param>
        /// <remarks>
        /// This feedback will be stored in TempData and can be displayed on the next returned view by using:
        /// @{ Html.RenderPartial("~/Views/Shared/DisplayTemplates/_Feedback.cshtml"); }
        /// in the view.
        /// </remarks>
        protected void ProvideFeedback(MessageType messageType, string message)
        {
            TempData["Message"] = new ProcessViewModelMessage(
                messageType,
                message);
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
            var groupAccount = group.GetAccount(GetCurrentUser());
            PermissionChecker.RequirePermission(groupAccount, permission);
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
            var memberExpression = field.Body as MemberExpression;
            return memberExpression?.Member.Name;
        }
    }
}
