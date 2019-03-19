using System.Collections.Generic;
using Nato.Cms.Domain.Models.DeleteUser.Enums;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// The request object with details of all the calendar events that the <see cref="User"/> being deleted is the author of.
    /// </summary>
    public class DeleteUserCalendarEventsRequest : IDeleteUserRequest
    {
        /// <summary>
        /// Gets or sets the calendar events where the <see cref="User"/> being deleted is the author of.
        /// </summary>
        public IEnumerable<DeleteUserCalendarEventItemRequest> CalendarEvents { get; set; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/>.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="User"/> can be deleted.
        /// </summary>
        public bool CanBeDeleted => true;

        /// <summary>
        /// Gets the delete user request type.
        /// </summary>
        public DeleteUserRequestType RequestType => DeleteUserRequestType.CalendarEvents;
    }
}
