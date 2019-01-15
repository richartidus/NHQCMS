using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Collaborations;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="AssignNewOriginatorOfCollaborationViewModelBuilder"/>.
    /// </summary>
    public interface IAssignNewOriginatorOfCollaborationViewModelBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/> being deleted.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>This builder.</returns>
        AssignNewOriginatorOfCollaborationViewModelBuilder SetUserBeingDeleted(User user);

        /// <summary>
        /// Method for setting the <see cref="DocumentCollaboration"/> to reassign the <see cref="DocumentCollaboration.OriginatorUser"/> for.
        /// </summary>
        /// <param name="collaboration">The <see cref="DocumentCollaboration"/> to reassign the <see cref="DocumentCollaboration.OriginatorUser"/> for.</param>
        /// <returns>This builder.</returns>
        AssignNewOriginatorOfCollaborationViewModelBuilder SetCollaboration(DocumentCollaboration collaboration);

        /// <summary>
        /// Method for building the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        /// <returns>Built <see cref="AssignNewUserViewModel"/>.</returns>
        AssignNewUserViewModel Build();
    }
}