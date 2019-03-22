using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DeleteUser.Enums;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser
{
    /// <summary>
    /// Factory for returning a <see cref="IDeleteUserBuilder"/>.
    /// </summary>
    public class DeleteUserBuilderFactory : IDeleteUserBuilderFactory
    {
        /// <summary>
        /// Builders for building a <see cref="IDeleteUserRequest"/>.
        /// </summary>
        private readonly IEnumerable<IDeleteUserBuilder> _deleteUserRequestBuilders;

        /// <summary>
        /// The <see cref="User"/> being deleted.
        /// </summary>
        private User _userBeingDeleted;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserBuilderFactory"/> class.
        /// </summary>
        /// <param name="deleteUserRequestBuilders">Builders for building a <see cref="IDeleteUserRequest"/>.</param>
        public DeleteUserBuilderFactory(
            IEnumerable<IDeleteUserBuilder> deleteUserRequestBuilders)
        {
            _deleteUserRequestBuilders = deleteUserRequestBuilders
                ?? throw new ArgumentNullException(nameof(deleteUserRequestBuilders));
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> being deleted.
        /// </summary>
        /// <param name="userBeingDeleted">The <see cref="User"/> being deleted.</param>
        /// <returns>This <see cref="IDeleteUserBuilderFactory"/>.</returns>
        public IDeleteUserBuilderFactory SetUser(User userBeingDeleted)
        {
            _userBeingDeleted = userBeingDeleted;
            return this;
        }

        /// <summary>
        /// Method for getting and returning the <see cref="IDeleteUserRequest"/> for the given <see cref="DeleteUserRequestType"/>.
        /// </summary>
        /// <param name="type">The type of <see cref="IDeleteUserRequest"/> to return.</param>
        /// <returns>A <see cref="IDeleteUserRequest"/>.</returns>
        public IDeleteUserRequest GetDeleteUserRequest(DeleteUserRequestType type)
        {
            Validate();
            var returnValue = default(IDeleteUserRequest);
            switch (type)
            {
                case DeleteUserRequestType.CalendarEvents:
                    returnValue = GetDeleteUserRequestBuilder(type)
                        .SetUser(_userBeingDeleted)
                        .Build();
                    break;
                case DeleteUserRequestType.CollaborationOriginator:
                    returnValue = GetDeleteUserRequestBuilder(type)
                        .SetUser(_userBeingDeleted)
                        .Build();
                        break;
                case DeleteUserRequestType.DocumentCheckedOut:
                    returnValue = GetDeleteUserRequestBuilder(type)
                        .SetUser(_userBeingDeleted)
                        .Build();
                    break;
                case DeleteUserRequestType.DocumentOriginator:
                    returnValue = GetDeleteUserRequestBuilder(type)
                        .SetUser(_userBeingDeleted)
                        .Build();
                    break;
                case DeleteUserRequestType.DocumentReviewer:
                    returnValue = GetDeleteUserRequestBuilder(type)
                        .SetUser(_userBeingDeleted)
                        .Build();
                    break;
                case DeleteUserRequestType.GlobalRole:
                    returnValue = GetDeleteUserRequestBuilder(type)
                        .SetUser(_userBeingDeleted)
                        .Build();
                    break;
                case DeleteUserRequestType.HeadOfBranch:
                    returnValue = GetDeleteUserRequestBuilder(type)
                        .SetUser(_userBeingDeleted)
                        .Build();
                    break;
                case DeleteUserRequestType.LastGroupManager:
                    returnValue = GetDeleteUserRequestBuilder(type)
                        .SetUser(_userBeingDeleted)
                        .Build();
                    break;
                case DeleteUserRequestType.LastHeadOfDelegation:
                    returnValue = GetDeleteUserRequestBuilder(type)
                        .SetUser(_userBeingDeleted)
                        .Build();
                    break;
                case DeleteUserRequestType.MeetingAttendee:
                    returnValue = GetDeleteUserRequestBuilder(type)
                        .SetUser(_userBeingDeleted)
                        .Build();
                    break;
                default:
                    throw new InvalidOperationException($"{nameof(type)} is invalid");
            }

            return returnValue;
        }

        /// <summary>
        /// Method for getting the <see cref="IDeleteUserBuilder"/> for the given <see cref="DeleteUserRequestType"/>.
        /// </summary>
        /// <param name="type">The <see cref="DeleteUserRequestType"/> to get the <see cref="IDeleteUserBuilder"/> for.</param>
        /// <returns>The <see cref="IDeleteUserBuilder"/> for the given <see cref="DeleteUserRequestType"/>.</returns>
        private IDeleteUserBuilder GetDeleteUserRequestBuilder(DeleteUserRequestType type)
        {
            var returnResult = default(IDeleteUserBuilder);
            switch (type)
            {
                case DeleteUserRequestType.CalendarEvents:
                    returnResult = _deleteUserRequestBuilders
                        .Single(builder => builder.Type == type);
                    break;
                case DeleteUserRequestType.CollaborationOriginator:
                    returnResult = _deleteUserRequestBuilders
                        .Single(builder => builder.Type == type);
                    break;
                case DeleteUserRequestType.DocumentCheckedOut:
                    returnResult = _deleteUserRequestBuilders
                        .Single(builder => builder.Type == type);
                    break;
                case DeleteUserRequestType.DocumentOriginator:
                    returnResult = _deleteUserRequestBuilders
                        .Single(builder => builder.Type == type);
                    break;
                case DeleteUserRequestType.DocumentReviewer:
                    returnResult = _deleteUserRequestBuilders
                        .Single(builder => builder.Type == type);
                    break;
                case DeleteUserRequestType.GlobalRole:
                    returnResult = _deleteUserRequestBuilders
                        .Single(builder => builder.Type == type);
                    break;
                case DeleteUserRequestType.HeadOfBranch:
                    returnResult = _deleteUserRequestBuilders
                        .Single(builder => builder.Type == type);
                    break;
                case DeleteUserRequestType.LastGroupManager:
                    returnResult = _deleteUserRequestBuilders
                        .Single(builder => builder.Type == type);
                    break;
                case DeleteUserRequestType.LastHeadOfDelegation:
                    returnResult = _deleteUserRequestBuilders
                        .Single(builder => builder.Type == type);
                    break;
                case DeleteUserRequestType.MeetingAttendee:
                    returnResult = _deleteUserRequestBuilders
                        .Single(builder => builder.Type == type);
                    break;
                default:
                    throw new InvalidOperationException($"{nameof(type)} is invalid");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for ensuring that the factory is in the correct state to return <see cref="IDeleteUserRequest"/>s.
        /// </summary>
        private void Validate()
        {
            if (_userBeingDeleted == null)
            {
                throw new ArgumentNullException(nameof(_userBeingDeleted));
            }
        }
    }
}
