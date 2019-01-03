using System;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser
{
    /// <summary>
    /// Builder for building the <see cref="DeleteUserRequest"/> object.
    /// </summary>
    public class DeleteUserRequestBuilder : IDeleteUserRequestBuilder
    {
        /// <summary>
        /// Builder for building a <see cref="DeleteUserGlobalRoleRequest"/>.
        /// </summary>
        private readonly IDeleteUserGlobalRoleRequestBuilder _globalRoleRequestBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserDocumentOriginatorRequest"/>.
        /// </summary>
        private readonly IDeleteUserDocumentOriginatorRequestBuilder _documentOriginatorRequestBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserHeadOfBranchRequest"/>.
        /// </summary>
        private readonly IDeleteUserHeadOfBranchRequestBuilder _headOfBranchRequestBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserLastGroupManagerRequest"/>.
        /// </summary>
        private readonly IDeleteUserLastGroupManagerRequestBuilder _lastGroupManagerRequestBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserLastHeadOfDelegationRequest"/>.
        /// </summary>
        private readonly IDeleteUserLastHeadOfDelegationRequestBuilder _lastHeadOfDelegationBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserMeetingAttendeeRequest"/>.
        /// </summary>
        private readonly IDeleteUserMeetingAttendeeRequestBuilder _meetingAttendeeRequestBuilder;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserRequest"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserRequestBuilder"/> class.
        /// </summary>
        /// <param name="globalRoleRequestBuilder">Builder for building a <see cref="DeleteUserGlobalRoleRequest"/>.</param>
        /// <param name="documentOriginatorRequestBuilder">Builder for building a <see cref="DeleteUserDocumentOriginatorRequest"/>.</param>
        /// <param name="deleteUserHeadOfBranchRequestBuilder">Builder for building a <see cref="DeleteUserHeadOfBranchRequest"/>.</param>
        /// <param name="deleteUserLastGroupManagerRequestBuilder">Builder for building a <see cref="DeleteUserLastGroupManagerRequest"/>.</param>
        /// <param name="deleteUserLastHeadOfDelegationRequestBuilder">Builder for building a <see cref="DeleteUserLastHeadOfDelegationRequest"/>.</param>
        /// <param name="deleteUserMeetingAttendeeRequestBuilder">Builder for building a <see cref="DeleteUserMeetingAttendeeRequest"/>.</param>
        public DeleteUserRequestBuilder(
            IDeleteUserGlobalRoleRequestBuilder globalRoleRequestBuilder,
            IDeleteUserDocumentOriginatorRequestBuilder documentOriginatorRequestBuilder,
            IDeleteUserHeadOfBranchRequestBuilder deleteUserHeadOfBranchRequestBuilder,
            IDeleteUserLastGroupManagerRequestBuilder deleteUserLastGroupManagerRequestBuilder,
            IDeleteUserLastHeadOfDelegationRequestBuilder deleteUserLastHeadOfDelegationRequestBuilder,
            IDeleteUserMeetingAttendeeRequestBuilder deleteUserMeetingAttendeeRequestBuilder)
        {
            _globalRoleRequestBuilder = globalRoleRequestBuilder
                ?? throw new ArgumentNullException(nameof(globalRoleRequestBuilder), "Cannot be null");
            _documentOriginatorRequestBuilder = documentOriginatorRequestBuilder
                ?? throw new ArgumentNullException(nameof(documentOriginatorRequestBuilder), "Cannot be null");
            _headOfBranchRequestBuilder = deleteUserHeadOfBranchRequestBuilder
                ?? throw new ArgumentNullException(nameof(deleteUserHeadOfBranchRequestBuilder), "Cannot be null");
            _lastGroupManagerRequestBuilder = deleteUserLastGroupManagerRequestBuilder
                ?? throw new ArgumentNullException(nameof(deleteUserLastGroupManagerRequestBuilder), "Cannot be null");
            _lastHeadOfDelegationBuilder = deleteUserLastHeadOfDelegationRequestBuilder
                ?? throw new ArgumentNullException(nameof(deleteUserLastHeadOfDelegationRequestBuilder), "Cannot be null");
            _meetingAttendeeRequestBuilder = deleteUserMeetingAttendeeRequestBuilder
                ?? throw new ArgumentNullException(nameof(deleteUserMeetingAttendeeRequestBuilder));
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserRequest"/> for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserRequest"/> for.</param>
        /// <returns>This builder.</returns>
        public DeleteUserRequestBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserRequest"/> object.
        /// </summary>
        /// <returns>The <see cref="DeleteUserRequest"/> object.</returns>
        public DeleteUserRequest Build()
        {
            Validate();
            var deleteUserRequest = new DeleteUserRequest()
            {
                User = _user,
                GlobalRoleCheck = BuildGlobalRoleRequest(),
                DocumentOriginatorCheck = BuildDocumentOriginatorRequest(),
                HeadOfBranchCheck = BuildHeadOfBranchRequest(),
                LastGroupManagerCheck = BuildLastGroupManagerRequest(),
                LastHeadOfDelegationCheck = BuildLastHeadOfDelegationRequest(),
                MeetingAttendeeCheck = BuildMeetingAttendeeRequrest()
            };

            return deleteUserRequest;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserGlobalRoleRequest"/> object.
        /// </summary>
        /// <returns>A <see cref="DeleteUserGlobalRoleRequest"/> object.</returns>
        private DeleteUserGlobalRoleRequest BuildGlobalRoleRequest()
        {
            return _globalRoleRequestBuilder
                .SetUser(_user)
                .Build();
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserDocumentOriginatorRequest"/> object.
        /// </summary>
        /// <returns>A <see cref="DeleteUserDocumentOriginatorRequest"/> object.</returns>
        private DeleteUserDocumentOriginatorRequest BuildDocumentOriginatorRequest()
        {
            return _documentOriginatorRequestBuilder
                .SetUser(_user)
                .Build();
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserHeadOfBranchRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserHeadOfBranchRequest"/>.</returns>
        private DeleteUserHeadOfBranchRequest BuildHeadOfBranchRequest()
        {
            return _headOfBranchRequestBuilder
                .SetUser(_user)
                .Build();
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserLastGroupManagerRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserLastGroupManagerRequest"/>.</returns>
        private DeleteUserLastGroupManagerRequest BuildLastGroupManagerRequest()
        {
            return _lastGroupManagerRequestBuilder
                .SetUser(_user)
                .Build();
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserLastHeadOfDelegationRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserLastHeadOfDelegationRequest"/>.</returns>
        private DeleteUserLastHeadOfDelegationRequest BuildLastHeadOfDelegationRequest()
        {
            return _lastHeadOfDelegationBuilder
                .SetUser(_user)
                .Build();
        }

        /// <summary>
        /// Build and returns the <see cref="DeleteUserMeetingAttendeeRequest"/>.
        /// </summary>
        /// <returns>A <see cref="DeleteUserMeetingAttendeeRequest"/>.</returns>
        private DeleteUserMeetingAttendeeRequest BuildMeetingAttendeeRequrest()
        {
            return _meetingAttendeeRequestBuilder
                .SetUser(_user)
                .Build();
        }

        /// <summary>
        /// Ensures that the <see cref="DeleteUserRequestBuilder"/> is in a valid state to build.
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
