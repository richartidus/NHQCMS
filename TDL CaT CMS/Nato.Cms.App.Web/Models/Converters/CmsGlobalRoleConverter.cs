using System.Collections.Generic;
using Nato.Cms.App.Web.Models.CmsGlobalRoles;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Converters
{
    /// <summary>
    /// Converter from the provided model to a <see cref="CmsGlobalRole"/>.
    /// </summary>
    public class CmsGlobalRoleConverter
    {
        /// <summary>
        /// Converts a <see cref="CmsGlobalRoleManageViewModel"/> to a list of <see cref="CmsGlobalRole"/>s.
        /// </summary>
        /// <param name="viewModel">The view model to convert.</param>
        /// <returns>The list of <see cref="CmsGlobalRole"/>s, converted from a <see cref="CmsGlobalRoleManageViewModel"/>.</returns>
        public List<CmsGlobalRole> ToDomainModel(CmsGlobalRoleManageViewModel viewModel)
        {
            var roles = new List<CmsGlobalRole>();
            var directorRole = new CmsGlobalRole(viewModel.DirectorUserRoleId)
            {
                Role = GlobalRole.Director,
                UserId = viewModel.DirectorUserId
            };
            roles.Add(directorRole);

            var deputyDirectorRole = new CmsGlobalRole(viewModel.DeputyDirectoryUserRoleId)
            {
                Role = GlobalRole.DeputyDirector,
                UserId = viewModel.DeputyDirectorId
            };
            roles.Add(deputyDirectorRole);

            var chairmanRole = new CmsGlobalRole(viewModel.ChairmanUserRoleId)
            {
                Role = GlobalRole.NationalCoViceChairman,
                UserId = viewModel.ChairmanId
            };
            roles.Add(chairmanRole);

            var dgimsRole = new CmsGlobalRole(viewModel.DgimsUserRoleId)
            {
                Role = GlobalRole.Dgims,
                UserId = viewModel.DgimsId
            };
            roles.Add(dgimsRole);

            return roles;
        }
    }
}
