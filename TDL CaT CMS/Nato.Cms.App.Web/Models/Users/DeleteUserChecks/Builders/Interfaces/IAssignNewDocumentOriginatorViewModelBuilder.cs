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
        AssignNewDocumentOriginatorViewModelBuilder SetUserBeingDeleted(User user);

        /// <summary>
        /// Method for setting the document to reassign the originator for.
        /// </summary>
        /// <param name="document">The document to reassign the user for.</param>
        /// <returns>This builder.</returns>
        AssignNewDocumentOriginatorViewModelBuilder SetDocument(ImsDocument document);

        /// <summary>
        /// Builds the <see cref="AssignNewUserViewModel"/>.
        /// </summary>
        /// <returns>A built <see cref="AssignNewUserViewModel"/>.</returns>
        AssignNewUserViewModel Build();
    }
}