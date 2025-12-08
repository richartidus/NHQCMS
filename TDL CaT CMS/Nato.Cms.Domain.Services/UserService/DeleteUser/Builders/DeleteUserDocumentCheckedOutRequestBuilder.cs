using System;
using System.Collections.Generic;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.BackgroundTasks;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DeleteUser.Enums;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Services.BackgroundTasks;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserDocumentCheckedOutRequest"/>.
    /// </summary>
    public class DeleteUserDocumentCheckedOutRequestBuilder : IDeleteUserBuilder
    {
        /// <summary>
        /// Service for interaction with <see cref="Document"/> entities.
        /// </summary>
        private readonly IDocumentService _documentService;

        /// <summary>
        /// Pipeline to the <see cref="IUserBackgroundTaskService"/>.
        /// </summary>
        private readonly IUserBackgroundTaskService _userBackgroundTaskService;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserDocumentCheckedOutRequest"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// The <see cref="BackgroundTaskState"/> to build the <see cref="DeleteUserDocumentCheckedOutRequest"/> for.
        /// </summary>
        private BackgroundTaskState _backgroundTaskState;

        /// <summary>
        /// The <see cref="UserBackgroundTask"/> to build the <see cref="DeleteUserDocumentCheckedOutRequest"/> for.
        /// </summary>
        private UserBackgroundTask _deleteUserBackgroundTask;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserDocumentCheckedOutRequestBuilder"/> class.
        /// </summary>
        /// <param name="documentService">Service for interaction with <see cref="Document"/> entities.</param>
        /// <param name="userBackgroundTaskService">The injected <see cref="IUserBackgroundTaskService"/>.</param>
        public DeleteUserDocumentCheckedOutRequestBuilder(IDocumentService documentService, IUserBackgroundTaskService userBackgroundTaskService)
        {
            _documentService = documentService
                ?? throw new ArgumentNullException(nameof(documentService), "Cannot be null");
            _userBackgroundTaskService = userBackgroundTaskService
                ?? throw new ArgumentNullException(nameof(userBackgroundTaskService), "Cannot be null");
        }

        /// <summary>
        /// Gets the builder type.
        /// </summary>
        public DeleteUserRequestType Type => DeleteUserRequestType.DocumentCheckedOut;

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserDocumentCheckedOutRequest"/> for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserDocumentCheckedOutRequest"/> for.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserDocumentCheckedOutRequest"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserDocumentCheckedOutRequest"/>.</returns>
        public IDeleteUserRequest Build()
        {
            Validate();
            return new DeleteUserDocumentCheckedOutRequest()
            {
                UserId = _user.Id,
                UserBackgroundTask = GetUserBackgroundTask()
            };
        }

        /// <summary>
        /// Method for getting the <see cref="UserBackgroundTask"/> associated with the <see cref="User"/> pending deletion.
        /// </summary>
        /// <returns>A <see cref="UserBackgroundTask"/>.</returns>
        private UserBackgroundTask GetUserBackgroundTask()
        {
            var backgroundTask = default(UserBackgroundTask);

            // We should definitely have a Delete User Background Task at this point. If we can't find it, we'll wait for hangfire to finish creating it.
            if (_userBackgroundTaskService.HasActiveBackgroundTask(_user) != true)
            {
                while (backgroundTask == null)
                {
                    backgroundTask = _userBackgroundTaskService.GetBackgroundTaskForUser(_user);
                }
            }
            else
            {
                backgroundTask = _userBackgroundTaskService.GetBackgroundTaskForUser(_user);
            }

            return backgroundTask;
        }

        /// <summary>
        /// Ensures that the builder is in a valid state to build.
        /// </summary>
        private void Validate()
        {
            if (_user == null)
            {
                throw new BuilderException($"{nameof(SetUser)} not called", nameof(_user));
            }
        }
    }
}
