namespace Nato.Cms.Domain.Services.PermissionService.Exceptions
{
    /// <summary>
    /// Exception for when an account does not have the required permission.
    /// </summary>
    public class AccountPermissionException : BasePermissionException
    {
        /// <summary>
        /// Exception thrown when an account does not have the required permission.
        /// </summary>
        /// <param name="message">Details for the exception.</param>
        public AccountPermissionException(string message) : base(message) { }
    }
}
