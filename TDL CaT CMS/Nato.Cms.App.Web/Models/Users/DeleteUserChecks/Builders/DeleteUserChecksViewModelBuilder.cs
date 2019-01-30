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
        /// Builder for building a <see cref="DeleteUserCalendarEventsViewModel"/>.
        /// </summary>
        private readonly IDeleteUserCalendarEventsViewModelBuilder _calendarEventsViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserMeetingAttendeeViewModel"/>.
        /// </summary>
        private readonly IDeleteUserMeetingAttendeeViewModelBuilder _meetingAttendeeViewModelBuilder;

        /// <summary>
        /// Builder for building a <see cref="DeleteUserDocumentReviewerViewModel"/>.
        /// </summary>
        private readonly IDeleteUserDocumentReviewerViewModelBuilder _documentReviewerViewModelBuilder;

        /// <summary>
        /// The domain model for the <see cref="Meeting"/> attendee panel.
        /// </summary>
        private DeleteUserMeetingAttendeeRequest _meetingAttendeeDomainModel;

        /// <summary>
        /// The domain model for the document reviewer panel.
        /// </summary>
        private DeleteUserDocumentReviewerRequest _documentReviewerDomainModel;

        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserChecksViewModel"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserChecksViewModelBuilder"/> class.
        /// </summary>
        /// <param name="calendarEventsViewModelBuilder">View model builder for building a <see cref="DeleteUserCalendarEventsViewModel"/>.</param>
        /// <param name="meetingAttendeeViewModelBuilder">View model builder for building a <see cref="DeleteUserMeetingAttendeeViewModel"/>.</param>
        /// <param name="documentReviewerViewModelBuilder">View model builder for building a <see cref="DeleteUserDocumentReviewerViewModel"/>.</param>
        public DeleteUserChecksViewModelBuilder(
            IDeleteUserCalendarEventsViewModelBuilder calendarEventsViewModelBuilder,
            IDeleteUserMeetingAttendeeViewModelBuilder meetingAttendeeViewModelBuilder,
            IDeleteUserDocumentReviewerViewModelBuilder documentReviewerViewModelBuilder)
        {
            _calendarEventsViewModelBuilder = calendarEventsViewModelBuilder
                ?? throw new ArgumentNullException(nameof(calendarEventsViewModelBuilder), "Cannot be null");
            _meetingAttendeeViewModelBuilder = meetingAttendeeViewModelBuilder
                ?? throw new ArgumentNullException(nameof(meetingAttendeeViewModelBuilder), "Cannot be null");
            _documentReviewerViewModelBuilder = documentReviewerViewModelBuilder
                ?? throw new ArgumentNullException(nameof(documentReviewerViewModelBuilder), "Cannot be null");
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserChecksViewModel"/> for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to set.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserChecksViewModelBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Method for setting the <see cref="DeleteUserMeetingAttendeeRequest"/> to initialize the <see cref="DeleteUserMeetingAttendeeViewModel"/> wtih.
        /// </summary>
        /// <param name="meetingAttendeeDomainModel">The <see cref="DeleteUserMeetingAttendeeRequest"/> to initialize the <see cref="DeleteUserMeetingAttendeeViewModel"/> with.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserChecksViewModelBuilder SetMeetingAttendeeDomainModel(DeleteUserMeetingAttendeeRequest meetingAttendeeDomainModel)
        {
            _meetingAttendeeDomainModel = meetingAttendeeDomainModel;
            return this;
        }

        /// <summary>
        /// Method for setting the domain model for the <see cref="DeleteUserDocumentReviewerViewModel"/>.
        /// </summary>
        /// <param name="documentReviewerDomainModel">The <see cref="DeleteUserDocumentReviewerRequest"/> to initialize the <see cref="DeleteUserDocumentReviewerViewModel"/> with.</param>
        /// <returns>This builder.</returns>
        public IDeleteUserChecksViewModelBuilder SetDocumentReviewerDomainModel(DeleteUserDocumentReviewerRequest documentReviewerDomainModel)
        {
            _documentReviewerDomainModel = documentReviewerDomainModel;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserChecksViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserChecksViewModel"/>.</returns>
        public DeleteUserChecksViewModel Build()
        {
            Validate();

            return new DeleteUserChecksViewModel()
            {
                UserId = _user.Id,
                CalendarEventsViewModel = BuildCalendarEventsViewModel(),
                MeetingAttendeeViewModel = BuildMeetingAttendeeViewModel(),
                DocumentReviewerViewModel = BuildDocumentReviewerViewModel()
            };
        }

        /// <summary>
        /// Method for building and returning the <see cref="DeleteUserCalendarEventsViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserCalendarEventsViewModel"/>.</returns>
        private DeleteUserCalendarEventsViewModel BuildCalendarEventsViewModel()
        {
            return _calendarEventsViewModelBuilder
                .SetUser(_user)
                .Build();
        }

        /// <summary>
        /// Method for building and returning the <see cref="DeleteUserMeetingAttendeeViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserMeetingAttendeeViewModel"/>.</returns>
        private DeleteUserMeetingAttendeeViewModel BuildMeetingAttendeeViewModel()
        {
            var returnResult = default(DeleteUserMeetingAttendeeViewModel);
            if (_meetingAttendeeDomainModel == null)
            {
                returnResult = _meetingAttendeeViewModelBuilder
                    .SetUser(_user)
                    .Build();
            }
            else
            {
                returnResult = _meetingAttendeeViewModelBuilder
                    .SetUser(_user)
                    .SetDomainModel(_meetingAttendeeDomainModel)
                    .Build();
            }

            return returnResult;
        }

        /// <summary>
        /// Method for building and returning the <see cref="DeleteUserDocumentReviewerViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserDocumentReviewerViewModel"/>.</returns>
        private DeleteUserDocumentReviewerViewModel BuildDocumentReviewerViewModel()
        {
            return _documentReviewerViewModelBuilder
                    .SetDomainModel(_documentReviewerDomainModel)
                    .Build();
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

            if (_documentReviewerDomainModel == null)
            {
                throw new BuilderException($"{nameof(SetDocumentReviewerDomainModel)} not called", nameof(_documentReviewerDomainModel));
            }

            if (_meetingAttendeeDomainModel == null)
            {
                throw new BuilderException($"{nameof(SetMeetingAttendeeDomainModel)} not called", nameof(_meetingAttendeeDomainModel));
            }
        }
    }
}