using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Nato.Cms.App.Web.Models.Converters
{
    /// <summary>
    /// Class responsible for the conversion of Domain CmsGlobalRoles to View Models, and vice versa
    /// </summary>
    public class CmsGlobalRoleConverter
    {
        /// <summary>
        /// Convert a CmsGlobalRole domain model to a view model
        /// </summary>
        /// <param name="role">Role to convert to a view model</param>
        /// <returns>View model, derived from a domain model</returns>
        public CmsGlobalRoleViewModel ToViewModel(CmsGlobalRole role)
        {
            var viewModel = new CmsGlobalRoleViewModel(role.Id)
            {
                Role = role.Role,
                Users = new List<User>()
            };
            viewModel.Users.Add(role.User);
            return viewModel;
        }

        /// <summary>
        /// Convert a list of CmsGlobalRole domain models to a list of view models
        /// </summary>
        /// <param name="roles">Roles to convert to a list of view models</param>
        /// <returns>View models of CmsGlobalRoel, derived from a list of domain models</returns>
        public IEnumerable<CmsGlobalRoleViewModel> ToViewModels(IEnumerable<CmsGlobalRole> roles)
        {
            var roleViewModels = new List<CmsGlobalRoleViewModel>();
            foreach(var role in roles)
            {
                var viewModel = this.ToViewModel(role);
                roleViewModels.Add(viewModel);
            }

            return roleViewModels;
        }

   
    }
}