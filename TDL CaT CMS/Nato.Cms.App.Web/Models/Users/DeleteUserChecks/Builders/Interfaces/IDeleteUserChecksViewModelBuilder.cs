using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DeleteUser;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserChecksViewModelBuilder"/>.
    /// </summary>
    public interface IDeleteUserChecksViewModelBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserChecksViewModel"/> for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to set</param>
        /// <returns>This builder</returns>
        IDeleteUserChecksViewModelBuilder SetUser(User user);

        /// <summary>
        /// Method for setting the <see cref="DeleteUserMeetingAttendeeRequest"/> to initialize the view model with.
        /// </summary>
        /// <param name="meetingAttendeeDomainModel">The <see cref="DeleteUserMeetingAttendeeRequest"/> to initialize the <see cref="DeleteUserMeetingAttendeeViewModel"/> with.</param>
        /// <returns>This builder.</returns>
        IDeleteUserChecksViewModelBuilder SetMeetingAttendeeDomainModel(DeleteUserMeetingAttendeeRequest meetingAttendeeDomainModel);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserChecksViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserChecksViewModel"/>.</returns>
        DeleteUserChecksViewModel Build();
    }
}