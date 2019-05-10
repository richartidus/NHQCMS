using System;
using System.Collections.Generic;
using System.Linq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Interfaces;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DeleteUser.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Factory for getting and returning <see cref="IDeleteUserViewModel"/>s.
    /// </summary>
    public class DeleteUserViewModelBuilderFactory : IDeleteUserViewModelBuilderFactory
    {
        /// <summary>
        /// The <see cref="IDeleteUserViewModelBuilder"/>s to get the <see cref="IDeleteUserViewModel"/>s.
        /// </summary>
        private readonly IEnumerable<IDeleteUserViewModelBuilder> _deleteUserViewModelBuilders;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserViewModelBuilderFactory"/> class.
        /// </summary>
        /// <param name="deleteUserViewModelBuilders">The <see cref="IDeleteUserViewModelBuilder"/>s to return the <see cref="IDeleteUserViewModel"/>s.</param>
        public DeleteUserViewModelBuilderFactory(
            IEnumerable<IDeleteUserViewModelBuilder> deleteUserViewModelBuilders)
        {
            _deleteUserViewModelBuilders = deleteUserViewModelBuilders
                ?? throw new ArgumentNullException(nameof(deleteUserViewModelBuilders), "Cannot be null");
        }

        /// <summary>
        /// Method for getting the <see cref="IDeleteUserViewModel"/> for the given <see cref="IDeleteUserRequest"/>.
        /// </summary>
        /// <param name="request">The <see cref="IDeleteUserRequest"/> to get the <see cref="IDeleteUserViewModel"/> for.</param>
        /// <returns>A <see cref="IDeleteUserViewModel"/> for the given <see cref="IDeleteUserRequest"/>.</returns>
        public IDeleteUserViewModel GetViewModel(IDeleteUserRequest request)
        {
            request.EnsureNotNull(nameof(request));
            var returnResult = default(IDeleteUserViewModel);
            switch (request.RequestType)
            {
                case DeleteUserRequestType.CalendarEvents:
                    returnResult = GetViewModelBuilder(request.RequestType)
                        .SetDomainModel(request)
                        .Build();
                    break;
                case DeleteUserRequestType.CollaborationOriginator:
                    returnResult = GetViewModelBuilder(request.RequestType)
                        .SetDomainModel(request)
                        .Build();
                    break;
                case DeleteUserRequestType.DocumentCheckedOut:
                    returnResult = GetViewModelBuilder(request.RequestType)
                        .SetDomainModel(request)
                        .Build();
                    break;
                case DeleteUserRequestType.DocumentOriginator:
                    returnResult = GetViewModelBuilder(request.RequestType)
                        .SetDomainModel(request)
                        .Build();
                    break;
                case DeleteUserRequestType.DocumentReviewer:
                    returnResult = GetViewModelBuilder(request.RequestType)
                        .SetDomainModel(request)
                        .Build();
                    break;
                case DeleteUserRequestType.GlobalRole:
                    returnResult = GetViewModelBuilder(request.RequestType)
                        .SetDomainModel(request)
                        .Build();
                    break;
                case DeleteUserRequestType.HeadOfBranch:
                    returnResult = GetViewModelBuilder(request.RequestType)
                        .SetDomainModel(request)
                        .Build();
                    break;
                case DeleteUserRequestType.LastGroupManager:
                    returnResult = GetViewModelBuilder(request.RequestType)
                        .SetDomainModel(request)
                        .Build();
                    break;
                case DeleteUserRequestType.LastHeadOfDelegation:
                    returnResult = GetViewModelBuilder(request.RequestType)
                        .SetDomainModel(request)
                        .Build();
                    break;
                case DeleteUserRequestType.MeetingAttendee:
                    returnResult = GetViewModelBuilder(request.RequestType)
                        .SetDomainModel(request)
                        .Build();
                    break;
                default:
                    throw new InvalidOperationException($"{nameof(request.RequestType)} is invalid");
            }

            return returnResult;
        }

        /// <summary>
        /// Method for getting the <see cref="IDeleteUserViewModelBuilder"/> for the given <see cref="DeleteUserRequestType"/>.
        /// </summary>
        /// <param name="type">The <see cref="DeleteUserRequestType"/> to get the <see cref="IDeleteUserViewModelBuilder"/> for.</param>
        /// <returns>The <see cref="IDeleteUserViewModelBuilder"/> for the given <see cref="DeleteUserRequestType"/>.</returns>
        private IDeleteUserViewModelBuilder GetViewModelBuilder(DeleteUserRequestType type)
        {
            var returnResult = default(IDeleteUserViewModelBuilder);
            switch (type)
            {
                case DeleteUserRequestType.CalendarEvents:
                    returnResult = _deleteUserViewModelBuilders
                        .Single(builder => builder.BuilderType == type);
                    break;
                case DeleteUserRequestType.CollaborationOriginator:
                    returnResult = _deleteUserViewModelBuilders
                        .Single(builder => builder.BuilderType == type);
                    break;
                case DeleteUserRequestType.DocumentCheckedOut:
                    returnResult = _deleteUserViewModelBuilders
                        .Single(builder => builder.BuilderType == type);
                    break;
                case DeleteUserRequestType.DocumentOriginator:
                    returnResult = _deleteUserViewModelBuilders
                        .Single(builder => builder.BuilderType == type);
                    break;
                case DeleteUserRequestType.DocumentReviewer:
                    returnResult = _deleteUserViewModelBuilders
                        .Single(builder => builder.BuilderType == type);
                    break;
                case DeleteUserRequestType.GlobalRole:
                    returnResult = _deleteUserViewModelBuilders
                        .Single(builder => builder.BuilderType == type);
                    break;
                case DeleteUserRequestType.HeadOfBranch:
                    returnResult = _deleteUserViewModelBuilders
                        .Single(builder => builder.BuilderType == type);
                    break;
                case DeleteUserRequestType.LastGroupManager:
                    returnResult = _deleteUserViewModelBuilders
                        .Single(builder => builder.BuilderType == type);
                    break;
                case DeleteUserRequestType.LastHeadOfDelegation:
                    returnResult = _deleteUserViewModelBuilders
                        .Single(builder => builder.BuilderType == type);
                    break;
                case DeleteUserRequestType.MeetingAttendee:
                    returnResult = _deleteUserViewModelBuilders
                        .Single(builder => builder.BuilderType == type);
                    break;
                default:
                    throw new InvalidOperationException($"{nameof(type)} is invalid");
            }

            return returnResult;
        }
    }
}