using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.Domain.Models.Extensions
{
    /// <summary>
    /// Extension methods for the <see cref="AdditionalRole"/> enum.
    /// </summary>
    public static class AdditionalRoleExtensions
    {
        /// <summary>
        /// Retrieve the <see cref="PermissionRole"/> equivalent for a <see cref="AdditionalRole"/>.
        /// </summary>
        /// <param name="role">Role to retrieve <see cref="PermissionRole"/> for.</param>
        /// <returns>The corresponding <see cref="PermissionRole"/> for the provided <see cref="AdditionalRole"/>.</returns>
        public static PermissionRole? AccountPermissionRole(this AdditionalRole role)
        {
            var returnRole = default(PermissionRole?);

            switch (role)
            {
                case AdditionalRole.Chairperson:
                case AdditionalRole.CoChairperson:

                    returnRole = PermissionRole.Chairperson;
                    break;

                case AdditionalRole.ViceChairperson:
                case AdditionalRole.CoViceChairperson:
                case AdditionalRole.Secretary:

                    returnRole = PermissionRole.ViceChairperson;
                    break;
            }

            return returnRole;
        }
    }
}
