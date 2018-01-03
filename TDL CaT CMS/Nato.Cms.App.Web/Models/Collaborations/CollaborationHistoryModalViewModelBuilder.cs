using System.Linq;
using Nato.Cms.Common.Exceptions;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Extensions;

namespace Nato.Cms.App.Web.Models.Collaborations
{
    /// <summary>
    /// Builds view models for modals showing the collaboration history of a revision.
    /// </summary>
    public class CollaborationHistoryModalViewModelBuilder
    {
        /// <summary>
        /// <see cref="Revision"/> to build the view model for.
        /// </summary>
        private Revision _revision;

        /// <summary>
        /// <see cref="User"/> to build the view model for.
        /// </summary>
        private User _user;

        /// <summary>
        /// Sets the <see cref="Revision"/> to build the view model for.
        /// </summary>
        /// <param name="revision">Revision to build the history view model for.</param>
        /// <returns>Updated builder.</returns>
        public CollaborationHistoryModalViewModelBuilder SetRevision(Revision revision)
        {
            _revision = revision;
            return this;
        }

        /// <summary>
        /// Sets the <see cref="User"/> to build the view model for.
        /// </summary>
        /// <param name="user">User to build the history view model for.</param>
        /// <returns>Updated builder.</returns>
        public CollaborationHistoryModalViewModelBuilder SetUser(User user)
        {
            _user = user;
            return this;
        }

        /// <summary>
        /// Builds the view model.
        /// </summary>
        /// <returns>View model of collaborations for the <see cref="Revision"/>.</returns>
        public CollaborationHistoryModalViewModel Build()
        {
            Validate();

            var viewableCollaborations = _revision.Collaborations.Where(collaboration => collaboration.UserCanViewCollaborationHistory(_user));
            return new CollaborationHistoryModalViewModel(viewableCollaborations);
        }

        /// <summary>
        /// Ensures the builder is in a valid state to call <see cref="Build"/>.
        /// </summary>
        private void Validate()
        {
            if (_revision == null)
            {
                throw new BuilderException($"{nameof(SetRevision)} not called or set to null.", nameof(SetRevision));
            }
        }
    }
}
