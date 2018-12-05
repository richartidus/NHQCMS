namespace Nato.Cms.Domain.Models.DeleteUser
{
    /// <summary>
    /// Base class for all delete <see cref="User"/> request objects.
    /// </summary>
    public abstract class BaseDeleteUserRequest
    {
        /// <summary>
        /// Gets a value indicating whether an action is required.
        /// </summary>
        public abstract bool IsValid { get; }

        /// <summary>
        /// Gets or sets the <see cref="User"/> to delete.
        /// </summary>
        public User User { get; set; }
    }
}
