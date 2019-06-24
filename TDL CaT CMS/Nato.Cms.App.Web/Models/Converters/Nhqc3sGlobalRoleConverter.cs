using System.Collections.Generic;
using Nato.Cms.App.Web.Models.Nhqc3sGlobalRoles;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;

namespace Nato.Cms.App.Web.Models.Converters
{
    /// <summary>
    /// Converter from the provided model to a <see cref="Nhqc3sGlobalRole"/>.
    /// </summary>
    public class Nhqc3sGlobalRoleConverter
    {
        /// <summary>
        /// Converts a <see cref="Nhqc3sGlobalRoleManageViewModel"/> to a list of <see cref="Nhqc3sGlobalRole"/>s.
        /// </summary>
        /// <param name="viewModel">The view model to convert.</param>
        /// <returns>The list of <see cref="Nhqc3sGlobalRole"/>s, converted from a <see cref="Nhqc3sGlobalRoleManageViewModel"/>.</returns>
        public List<Nhqc3sGlobalRole> ToDomainModel(Nhqc3sGlobalRoleManageViewModel viewModel)
        {
            var roles = new List<Nhqc3sGlobalRole>();
            var directorRole = new Nhqc3sGlobalRole(viewModel.DirectorUserRoleId)
            {
                Role = GlobalRole.Director,
                UserId = viewModel.DirectorUserId
            };
            roles.Add(directorRole);

            var deputyDirectorRole = new Nhqc3sGlobalRole(viewModel.DeputyDirectoryUserRoleId)
            {
                Role = GlobalRole.DeputyDirector,
                UserId = viewModel.DeputyDirectorId
            };
            roles.Add(deputyDirectorRole);

            var chairmanRole = new Nhqc3sGlobalRole(viewModel.ChairmanUserRoleId)
            {
                Role = GlobalRole.NationalCoViceChairman,
                UserId = viewModel.ChairmanId
            };
            roles.Add(chairmanRole);

            var dgimsRole = new Nhqc3sGlobalRole(viewModel.DgimsUserRoleId)
            {
                Role = GlobalRole.Dgims,
                UserId = viewModel.DgimsId
            };
            roles.Add(dgimsRole);

            return roles;
        }
    }
}
