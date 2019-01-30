using Nato.Cms.Domain.Models;

namespace Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces
{
    /// <summary>
    /// Interface for the <see cref="AssignNewDocumentOriginatorViewModelBuilder"/>.
    /// </summary>
    public interface IAssignNewDocumentOriginatorViewModelBuilder
    {
        /// <summary>
        /// Method for setting the <see cref="User"/> being deleted.
        /// </summary>
        /// <param name="user">The <see cref="User"/> being deleted.</param>
        /// <returns>This builder.</returns>
        IAssignNewDocumentOriginatorViewModelBuilder SetUserBeingDeleted(User user);

        /// <summary>
        /// Method for setting the <see cref="ImsDocument"/> to reassign the <see cref="ImsDocument.OriginatingUser"/> for.
        /// </summary>
        /// <param name="document">The <see cref="ImsDocument"/> to reassign the <see cref="User"/> for.</param>
        /// <returns>This builder.</returns>
        IAssignNewDocumentOriginatorViewModelBuilder SetDocument(ImsDocument document);

        /// <summary>
        /// Builds the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="AssignNewUserViewModel"/>.</returns>
        AssignNewUserViewModel Build();
    }
}