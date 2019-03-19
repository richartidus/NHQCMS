using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Interfaces;
using Nato.Cms.Common.Extensions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Models.DeleteUser.Enums;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks
{
    /// <summary>
    /// View model for delete <see cref="User"/> - calendar events warning.
    /// </summary>
    public class DeleteUserCalendarEventsViewModel : IDeleteUserViewModel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserCalendarEventsViewModel"/> class.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserCalendarEventsRequest"/> to initialize the <see cref="DeleteUserCalendarEventsViewModel"/> with.</param>
        public DeleteUserCalendarEventsViewModel(DeleteUserCalendarEventsRequest domainModel)
        {
            domainModel.EnsureNotNull(nameof(domainModel));

            CalendarEvents = domainModel.CalendarEvents
                .Select(calendarEvent => new DeleteUserCalendarEventsItemViewModel(calendarEvent));
            UserId = domainModel.UserId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserCalendarEventsViewModel"/> class.
        /// </summary>
        /// <remarks>Required for EF model binding.</remarks>
        public DeleteUserCalendarEventsViewModel()
        {
        }

        /// <summary>
        /// Gets or sets the <see cref="DeleteUserCalendarEventsItemViewModel"/>(s) that the <see cref="User"/> is the <see cref="DeleteUserCalendarEventsItemViewModel.EventAuthor"/> of.
        /// </summary>
        public IEnumerable<DeleteUserCalendarEventsItemViewModel> CalendarEvents { get; set; }

        /// <summary>
        /// Gets the number of <see cref="DeleteUserCalendarEventsItemViewModel"/>s that the <see cref="User"/> is the <see cref="DeleteUserCalendarEventsItemViewModel.EventAuthor"/> of.
        /// </summary>
        public int ActionsRequired
        {
            get
            {
                var returnResult = 0;
                if (CalendarEvents != null)
                {
                    returnResult = CalendarEvents.Count();
                }

                return returnResult;
            }
        }

        /// <summary>
        /// Gets a value indicating whether to show the <see cref="DeleteUserCalendarEventsItemViewModel"/>(s) warning panel or not.
        /// </summary>
        public bool ShowPanel
        {
            get
            {
                var returnResult = false;
                if (ActionsRequired > 0)
                {
                    returnResult = true;
                }

                return returnResult;
            }
        }

        /// <summary>
        /// Gets the <see cref="DeleteUserRequestType"/> of the <see cref="IDeleteUserViewModel"/>.
        /// </summary>
        public DeleteUserRequestType RequestType => DeleteUserRequestType.CalendarEvents;

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> being deleted.
        /// </summary>
        [Required]
        public int? UserId { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="User"/> can be deleted or not.
        /// </summary>
        public bool CanBeDeleted => true;
    }
}