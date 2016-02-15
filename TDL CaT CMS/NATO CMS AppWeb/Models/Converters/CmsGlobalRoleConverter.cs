using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models.Converters
{
    public class CmsGlobalRoleConverter
    {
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
            return roles;
        }

    }
}