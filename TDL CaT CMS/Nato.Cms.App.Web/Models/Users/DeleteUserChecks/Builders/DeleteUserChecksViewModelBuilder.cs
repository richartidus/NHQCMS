using System;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserChecksViewModel"/>.
    /// </summary>
    public class DeleteUserChecksViewModelBuilder : IDeleteUserChecksViewModelBuilder
    {
        /// <summary>
        /// Builder for building a <see cref="DeleteUserGlobalRoleHolderViewModel"/>.
        /// </summary>
        private readonly IDeleteUserGlobalRoleHolderViewModelBuilder _globalRoleHolderViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserDocumentOriginatorViewModel"/>.
        /// </summary>
        private readonly IDeleteUserDocumentOriginatorViewModelBuilder _documentOriginatorViewModelBuilder;

        /// <summary>.
        /// Builder for building a <see cref="DeleteUserHeadOfBranchViewModel"/>.
        /// </summary>
        private readonly IDeleteUserHeadOfBranchViewModelBuilder _headOfBranchViewModelBuilder;

        /// <summary>.
        /// Builder for building a <see cref="DeleteUserLastGroupManagerViewModel"/>.
        /// </summary>
        private readonly IDeleteUserLastGroupManagerViewModelBuilder _lastGroupManagerViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserLastHeadOfDelegationViewModel"/>.
        /// </summary>
        private readonly IDeleteUserLastHeadOfDelegationViewModelBuilder _lastHeadOfDelegationViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserCalendarEventsViewModel"/>.
        /// </summary>
        private readonly IDeleteUserCalendarEventsViewModelBuilder _calendarEventsViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserMeetingAttendeeViewModel"/>.
        /// </summary>
        private readonly IDeleteUserMeetingAttendeeViewModelBuilder _meetingAttendeeViewModelBuilder;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserChecksViewModel"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// The domain model to build the <see cref="DeleteUserChecksViewModel"/> with.
        /// </summary>
        private DeleteUserRequest _domainModel;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserChecksViewModelBuilder"/> class.
        /// </summary>
        /// <param name="globalRoleHolderViewModelBuilder">View model builder for building a <see cref="DeleteUserGlobalRoleHolderViewModel"/>.</param>
        /// <param name="documentOriginatorViewModelBuilder">View model builder for building a <see cref="DeleteUserDocumentOriginatorViewModel"/>.</param>
        /// <param name="headOfBranchViewModelBuilder">View model builder for building a <see cref="DeleteUserHeadOfBranchViewModel"/>.</param>
        /// <param name="lastGroupManagerViewModelBuilder">View model builder for building a <see cref="DeleteUserLastGroupManagerViewModel"/>.</param>
        /// <param name="lastHeadOfDelegationViewModelBuilder">View model builder for building a <see cref="DeleteUserLastHeadOfDelegationViewModel"/>.</param>
        /// <param name="calendarEventsViewModelBuilder">View model builder for building a <see cref="DeleteUserCalendarEventsViewModel"/>.</param>
        /// <param name="meetingAttendeeViewModelBuilder">View model builder for building a <see cref="DeleteUserMeetingAttendeeViewModelBuilder"/>.</param>
        public DeleteUserChecksViewModelBuilder(
            IDeleteUserGlobalRoleHolderViewModelBuilder globalRoleHolderViewModelBuilder,
            IDeleteUserDocumentOriginatorViewModelBuilder documentOriginatorViewModelBuilder,
            IDeleteUserHeadOfBranchViewModelBuilder headOfBranchViewModelBuilder,
            IDeleteUserLastGroupManagerViewModelBuilder lastGroupManagerViewModelBuilder,
            IDeleteUserLastHeadOfDelegationViewModelBuilder lastHeadOfDelegationViewModelBuilder,
            IDeleteUserCalendarEventsViewModelBuilder calendarEventsViewModelBuilder,
            IDeleteUserMeetingAttendeeViewModelBuilder meetingAttendeeViewModelBuilder)
        {
            _globalRoleHolderViewModelBuilder = globalRoleHolderViewModelBuilder
                ?? throw new ArgumentNullException(nameof(globalRoleHolderViewModelBuilder), "Cannot be null");
            _documentOriginatorViewModelBuilder = documentOriginatorViewModelBuilder
                ?? throw new ArgumentNullException(nameof(documentOriginatorViewModelBuilder), "Cannot be null");
            _headOfBranchViewModelBuilder = headOfBranchViewModelBuilder
                ?? throw new ArgumentNullException(nameof(headOfBranchViewModelBuilder), "Cannot be null");
            _lastGroupManagerViewModelBuilder = lastGroupManagerViewModelBuilder
                ?? throw new ArgumentNullException(nameof(lastGroupManagerViewModelBuilder), "Cannot be null");
            _lastHeadOfDelegationViewModelBuilder = lastHeadOfDelegationViewModelBuilder
                ?? throw new ArgumentNullException(nameof(lastHeadOfDelegationViewModelBuilder), "Cannot be null");
            _calendarEventsViewModelBuilder = calendarEventsViewModelBuilder
                ?? throw new ArgumentNullException(nameof(calendarEventsViewModelBuilder), "Cannot be null");
            _meetingAttendeeViewModelBuilder = meetingAttendeeViewModelBuilder
                ?? throw new ArgumentNullException(nameof(meetingAttendeeViewModelBuilder), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserChecksViewModel"/> for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to set.</param>
        /// <returns>This builder.</returns>
        public DeleteUserChecksViewModelBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Method for setting the domain model to build the <see cref="DeleteUserChecksViewModel"/> with.
        /// </summary>
        /// <param name="deleteUserRequest">The domain model.</param>
        /// <returns>This builder.</returns>
        public DeleteUserChecksViewModelBuilder SetDomainModel(DeleteUserRequest deleteUserRequest)
        {
            _domainModel = deleteUserRequest;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserChecksViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserChecksViewModel"/>.</returns>
        public DeleteUserChecksViewModel Build()
        {
            Validate();
            var viewModel = default(DeleteUserChecksViewModel);
            if (_domainModel == null)
            {
                viewModel = new DeleteUserChecksViewModel()
                {
                    UserId = _user.Id,
                    GlobalRoleHolderViewModel = BuildGlobalRoleHolderViewModel(),
                    DocumentOriginatorViewModel = BuildDocumentOriginatorCheckViewModel(),
                    HeadOfBranchViewModel = BuildHeadOfBranchViewModel(),
                    LastGroupManagerViewModel = BuildLastGroupManagerViewModel(),
                    LastHeadOfDelegationViewModel = BuildLastHeadOfDelegationViewModel(),
                    CalendarEventsViewModel = BuildCalendarEventsViewModel(),
                    MeetingAttendeeViewModel = BuildMeetingAttendeeViewModel()
                };
            }
            else
            {
                viewModel = new DeleteUserChecksViewModel(_domainModel)
                {
                    CalendarEventsViewModel = BuildCalendarEventsViewModel()
                };
            }

            return viewModel;
        }

        /// <summary>
        /// Method for building and returning the <see cref="DeleteUserGlobalRoleHolderViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserChecksViewModel"/>.</returns>
        private DeleteUserGlobalRoleHolderViewModel BuildGlobalRoleHolderViewModel()
        {
            var viewModel = default(DeleteUserGlobalRoleHolderViewModel);
            if (_domainModel == null)
            {
                viewModel = _globalRoleHolderViewModelBuilder
                    .SetUser(_user)
                    .Build();
            }
            else
            {
                viewModel = _globalRoleHolderViewModelBuilder
                    .SetUser(_user)
                    .SetDomainModel(_domainModel.GlobalRoleCheck)
                    .Build();
            }

            return viewModel;
        }

        /// <summary>
        /// Method for building and returning the <see cref="DeleteUserDocumentOriginatorViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserDocumentOriginatorViewModel"/>.</returns>
        private DeleteUserDocumentOriginatorViewModel BuildDocumentOriginatorCheckViewModel()
        {
            var viewModel = default(DeleteUserDocumentOriginatorViewModel);
            if (_domainModel == null)
            {
                viewModel = _documentOriginatorViewModelBuilder
                    .SetUser(_user)
                    .Build();
            }
            else
            {
                viewModel = _documentOriginatorViewModelBuilder
                    .SetUser(_user)
                    .SetDomainModel(_domainModel.DocumentOriginatorCheck)
                    .Build();
            }

            return viewModel;
        }

        /// <summary>
        /// Method for building and returning the <see cref="DeleteUserHeadOfBranchViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserHeadOfBranchViewModel"/>.</returns>
        private DeleteUserHeadOfBranchViewModel BuildHeadOfBranchViewModel()
        {
            var viewModel = default(DeleteUserHeadOfBranchViewModel);
            if (_domainModel == null)
            {
                viewModel = _headOfBranchViewModelBuilder
                    .SetUser(_user)
                    .Build();
            }
            else
            {
                viewModel = _headOfBranchViewModelBuilder
                    .SetUser(_user)
                    .SetDomainModel(_domainModel.HeadOfBranchCheck)
                    .Build();
            }

            return viewModel;
        }

        /// <summary>
        /// Method for building and returning the <see cref="DeleteUserLastGroupManagerViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserLastGroupManagerViewModel"/>.</returns>
        private DeleteUserLastGroupManagerViewModel BuildLastGroupManagerViewModel()
        {
            var viewModel = default(DeleteUserLastGroupManagerViewModel);
            if (_domainModel == null)
            {
                viewModel = _lastGroupManagerViewModelBuilder
                    .SetUser(_user)
                    .Build();
            }
            else
            {
                viewModel = _lastGroupManagerViewModelBuilder
                    .SetUser(_user)
                    .SetDomainModel(_domainModel.LastGroupManagerCheck)
                    .Build();
            }

            return viewModel;
        }

        /// <summary>
        /// Method for building and returning the <see cref="DeleteUserCalendarEventsViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserCalendarEventsViewModel"/>.</returns>
        private DeleteUserCalendarEventsViewModel BuildCalendarEventsViewModel()
        {
            var viewModel = default(DeleteUserCalendarEventsViewModel);
            viewModel = _calendarEventsViewModelBuilder
                .SetUser(_user)
                .Build();

            return viewModel;
        }

        /// <summary>
        /// Method for building and returning the <see cref="DeleteUserLastHeadOfDelegationViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserLastHeadOfDelegationViewModel"/>.</returns>
        private DeleteUserLastHeadOfDelegationViewModel BuildLastHeadOfDelegationViewModel()
        {
            var viewModel = default(DeleteUserLastHeadOfDelegationViewModel);
            if (_domainModel == null)
            {
                viewModel = _lastHeadOfDelegationViewModelBuilder
                    .SetUser(_user)
                    .Build();
            }
            else
            {
                viewModel = _lastHeadOfDelegationViewModelBuilder
                    .SetUser(_user)
                    .SetDomainModel(_domainModel.LastHeadOfDelegationCheck)
                    .Build();
            }

            return viewModel;
        }

        /// <summary>
        /// Method for building and returning the <see cref="DeleteUserMeetingAttendeeViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserMeetingAttendeeViewModel"/>.</returns>
        private DeleteUserMeetingAttendeeViewModel BuildMeetingAttendeeViewModel()
        {
            var viewModel = default(DeleteUserMeetingAttendeeViewModel);
            if (_domainModel == null)
            {
                viewModel = _meetingAttendeeViewModelBuilder
                    .SetUser(_user)
                    .Build();
            }
            else
            {
                viewModel = _meetingAttendeeViewModelBuilder
                    .SetUser(_user)
                    .SetDomainModel(_domainModel.MeetingAttendeeCheck)
                    .Build();
            }

            return viewModel;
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