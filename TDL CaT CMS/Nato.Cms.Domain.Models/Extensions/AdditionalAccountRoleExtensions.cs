using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;

namespace Nato.Cms.Domain.Models.Extensions
{
    /// <summary>
    /// Extension methods for the <see cref="AdditionalAccountRole"/> class.
    /// </summary>
    public static class AdditionalAccountRoleExtensions
    {
        /// <summary>
        /// Retrieve the <see cref="PermissionRole"/> equivalent for a <see cref="AdditionalAccountRole"/>.
        /// </summary>
        /// <param name="role">Role to retrieve <see cref="PermissionRole"/> for.</param>
        /// <returns>The corresponding <see cref="PermissionRole"/> for the provided <see cref="AdditionalAccountRole"/>.</returns>
        public static PermissionRole? AccountPermissionRole(this AdditionalAccountRole role)
        {
            var returnRole = default(PermissionRole?);

            switch (role.Role)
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
