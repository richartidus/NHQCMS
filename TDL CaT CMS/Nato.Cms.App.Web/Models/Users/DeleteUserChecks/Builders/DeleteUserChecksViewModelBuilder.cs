using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders
{
    /// <summary>
    /// Builder for building a <see cref="DeleteUserChecksViewModel"/>.
    /// </summary>
    public class DeleteUserChecksViewModelBuilder : IDeleteUserChecksViewModelBuilder
    {
        /// <summary>
        /// The <see cref="User"/> to build the <see cref="DeleteUserChecksViewModel"/> for.
        /// </summary>
        private User _user;

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteUserChecksViewModelBuilder"/> class.
        /// </summary>
        public DeleteUserChecksViewModelBuilder()
        {
        }

        /// <summary>
        /// Method for setting the <see cref="User"/> to build the <see cref="DeleteUserChecksViewModel"/> for.
        /// </summary>
        /// <param name="user">The <see cref="User"/> to set.</param>
        /// <returns>This builder</returns>
        public DeleteUserChecksViewModelBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds and returns the <see cref="DeleteUserChecksViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="DeleteUserChecksViewModel"/>.</returns>
        public DeleteUserChecksViewModel Build()
        {
            Validate();
            return new DeleteUserChecksViewModel(_user);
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