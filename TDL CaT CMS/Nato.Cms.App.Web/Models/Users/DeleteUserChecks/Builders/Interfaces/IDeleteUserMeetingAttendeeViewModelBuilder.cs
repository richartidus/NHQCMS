using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="IDeleteUserMeetingAttendeeViewModelBuilder"/>.
    /// </summary>
    public interface IDeleteUserMeetingAttendeeViewModelBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>This builder.</returns>
        IDeleteUserMeetingAttendeeViewModelBuilder SetUser(User user);

        /// <summary>
        /// Method for setting the <see cref="DeleteUserMeetingAttendeeRequest"/> to initialize the <see cref="DeleteUserMeetingAttendeeViewModel"/> with.
        /// </summary>
        /// <param name="domainModel">The <see cref="DeleteUserMeetingAttendeeRequest"/> to initialize the <see cref="DeleteUserMeetingAttendeeViewModel"/> with.</param>
        /// <returns>This builder.</returns>
        IDeleteUserMeetingAttendeeViewModelBuilder SetDomainModel(
            DeleteUserMeetingAttendeeRequest domainModel);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserMeetingAttendeeViewModel"/>.
        /// </summary>
        /// <returns>The built <see cref="DeleteUserMeetingAttendeeViewModel"/>.</returns>
        DeleteUserMeetingAttendeeViewModel Build();
    }
}