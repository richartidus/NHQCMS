using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="DeleteUserCalendarEventsViewModelBuilder"/>.
    /// </summary>
    public interface IDeleteUserCalendarEventsViewModelBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/>.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to build the <see cref="IDeleteUserCalendarEventsViewModelBuilder"/> for.</param>
        /// <returns>This builder.</returns>
        IDeleteUserCalendarEventsViewModelBuilder SetUser(User user);

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserCalendarEventsViewModel"/>.
        /// </summary>
        /// <returns>The built <see cref="DeleteUserCalendarEventsViewModel"/>.</returns>
        DeleteUserCalendarEventsViewModel Build();
    }
}