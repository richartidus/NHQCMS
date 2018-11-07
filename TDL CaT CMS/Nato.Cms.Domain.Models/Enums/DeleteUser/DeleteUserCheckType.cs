namespace Nato.Cms.Domain.Models.Enums.DeleteUser
{
    /// <summary>
    /// Enum for the different types of delete <see cref="User"/> checks.
    /// </summary>
    public enum DeleteUserCheckType
    {
        /// <summary>
        /// Used by the base class as the default value.
        /// </summary>
        Undefined = 0,

        /// <summary>
        /// If the check is for identifying whether the <see cref="User"/> is a <see cref="CmsGlobalRole"/> holder.
        /// </summary>
        GlobalCmsRoleCheck = 1,

        /// <summary>
        /// If the check is for identifying whether the <see cref="User"/> is the <see cref="ImsDocument.OriginatingUser"/>.
        /// </summary>
        DocumentOriginatorCheck = 2
    }
}
