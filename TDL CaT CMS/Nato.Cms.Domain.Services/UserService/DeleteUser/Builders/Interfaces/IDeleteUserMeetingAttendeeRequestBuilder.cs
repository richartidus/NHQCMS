using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces
{
    /// <summary>
    /// Interface for the see <see cref="DeleteUserMeetingAttendeeRequestBuilder"/>.
    /// </summary>
    public interface IDeleteUserMeetingAttendeeRequestBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserMeetingAttendeeRequest"/> object for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="DeleteUserMeetingAttendeeRequest"/>.</param>
        /// <returns>A <see cref="DeleteUserMeetingAttendeeRequest"/>.</returns>
        IDeleteUserMeetingAttendeeRequestBuilder SetUser(User user);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserMeetingAttendeeRequest"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserMeetingAttendeeRequest"/>.</returns>
        DeleteUserMeetingAttendeeRequest Build();
    }
}
