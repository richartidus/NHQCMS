using Nato.Cms.Domain.Models.DeleteUser.Enums;

namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// Base class for all delete <see cref="User"/> request objects.
    /// </summary>
    public interface IDeleteUserRequest
    {
        /// <summary>
        /// Gets a value indicating whether an action is required.
        /// </summary>
        bool CanBeDeleted { get; }

        /// <summary>
        /// Gets or sets the Id of the <see cref="User"/> being deleted.
        /// </summary>
        int UserId { get; set; }

        /// <summary>
        /// Gets the type of delete user request.
        /// </summary>
        DeleteUserRequestType RequestType { get; }
    }
}
