using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Converters;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for handling request for Cms-wide role management
    /// </summary>
    public class CmsGlobalRoleController : CmsController
    {
        /// <summary>
        /// Constructs the controller, providing the needed objects to inherit from the base class
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Primary controller repository</param>
        /// <param name="notificationService">Notification service to use for providing notifications</param>
        /// <param name="membershipService">Membership service to use for working with ASP.NET users.</param>
        /// <param name="profileService">Membership service to use for working with ASP.NET profiles.</param>
        public CmsGlobalRoleController(ILogger logger, UnitOfWork unitOfWork, INotificationService notificationService,
            IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
        }

        /// Returns a view for managing the cms-wide roles within the system
        /// </summary>
        /// <returns>A view for managing the cms-wide roles within the system</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Manage()
        {
            var roles = GetRepository<CmsGlobalRole>().Get();
            var viewModel = ConvertRolesToManageViewModel(roles);
            return View(viewModel);
        }

        /// <summary>
        /// Delete a user from the iHubPublishing role, and return a partial view with an updated view of users
        /// </summary>
        /// <param name="userToDelete">Id of the User to delete from the iHubPublishing role</param>
        /// <returns>Partial view with an updated view of users</returns>
        [HttpPost]
        [RequireSuperUser]
        public PartialViewResult DeleteUserFromIHub(int userToDelete)
        {
            var returnView = default(PartialViewResult);
            var role = GetRepository<CmsGlobalRole>().Get(r => r.UserId == userToDelete && r.Role == GlobalRole.iHubPublishing).FirstOrDefault();
            if(role != null)
            {
                GetRepository<CmsGlobalRole>().Delete(role.Id);
            }
            var globalRoles = GetRepository<CmsGlobalRole>().Get();
            var iHubUsers = RetrieveIHubUsers(globalRoles);
            returnView = PartialView("~/Views/CmsGlobalRole/_IHubPublishing.cshtml", iHubUsers);
            return returnView;
        }

        /// <summary>
        /// Delete a user from the iHubPublishing role, and return a partial view with an updated view of users
        /// </summary>
        /// <param name="userToAdd">Id of the user to add to the iHubPublishing role</param>
        /// <returns>Partial view with an updated view of users</returns>
        [HttpPost]
        [RequireSuperUser]
        public PartialViewResult AddUsertoIHub(int userToAdd)
        {
            var returnView = default(PartialViewResult);
            var roleRepo = GetRepository<CmsGlobalRole>();
            var user = GetRepository<User>().Get(userToAdd);
            if(user != null)
            {
                var globalRoles = roleRepo.Get();
                var ihubUsers = RetrieveIHubUsers(globalRoles);
                if(!ihubUsers.Any(u => u.UserId == user.Id))
                {
                    var newRole = new CmsGlobalRole()
                    {
                        Role = GlobalRole.iHubPublishing,
                        User = user,
                        UserId = user.Id
                    };
                    roleRepo.Save(newRole);
                }
            }

            var roles = roleRepo.Get();
            var iHubUsers = RetrieveIHubUsers(roles);
            returnView = PartialView("~/Views/CmsGlobalRole/_IHubPublishing.cshtml", iHubUsers);
            return returnView;        
        }

        /// <summary>
        /// Post action for updating roles within the Global Role Management
        /// </summary>
        /// <param name="viewModel">View Model containing the roles to be updated</param>
        /// <returns>Management view, containg the success and error messages where necessary </returns>
        [HttpPost]
        [RequireSuperUser]
        
        public ActionResult Manage(CmsGlobalRoleManageViewModel viewModel)
        {
            viewModel.SaveSuccess = false;
            var roleRepo = GetRepository<CmsGlobalRole>();
            if (ModelState.IsValid)
            {
                var converter = new CmsGlobalRoleConverter();
                var roleDomainModels = converter.ToDomainModel(viewModel);
                foreach (var role in roleDomainModels)
                {
                    if (role.UserId != null)
                    {
                        roleRepo.Save(role);
                        viewModel.SaveSuccess = true;
                    }
                }
            }
           
            viewModel.Users = GetUsersSelectList();
            viewModel.IHubUsers = RetrieveIHubUsers(roleRepo.Get());

            return View(viewModel);
        }

        /// <summary>
        /// Convert a list of roles to a manage view model
        /// </summary>
        /// <param name="roles">Roles to convert to a manage view model</param>
        /// <returns>A manage view model</returns>
        private CmsGlobalRoleManageViewModel ConvertRolesToManageViewModel(IEnumerable<CmsGlobalRole> roles)
        {
            var globalRoles = GetRepository<CmsGlobalRole>().Get();
           
            var manageViewModel = new CmsGlobalRoleManageViewModel()
            {

            };
            manageViewModel.DeputyDirectoryUserRoleId = RetrieveUserRoleId(GlobalRole.DeputyDirector, globalRoles);
            manageViewModel.DeputyDirectorId = RetrieveIdForRole(GlobalRole.DeputyDirector, globalRoles);

            manageViewModel.ChairmanUserRoleId = RetrieveUserRoleId(GlobalRole.NationalCoViceChairman, globalRoles);
            manageViewModel.ChairmanId = RetrieveIdForRole(GlobalRole.NationalCoViceChairman, globalRoles);

            manageViewModel.DirectorUserRoleId = RetrieveUserRoleId(GlobalRole.Director, globalRoles);
            manageViewModel.DirectorUserId = RetrieveIdForRole(GlobalRole.Director, globalRoles);

            manageViewModel.IHubUsers = RetrieveIHubUsers(globalRoles);

            manageViewModel.Users = GetUsersSelectList();

            return manageViewModel;
        }


        /// <summary>
        /// Build the Select List for the Users drop down list
        /// </summary>
        /// <returns>Select list of users for the Users drop down list</returns>
        private SelectList GetUsersSelectList()
        {
            var users = GetRepository<User>().Get()
                .Where(u => HasSupportStaff(u))
                .Select(u => new
            {
                FullName = string.Format("{0} {1}, {2}", u.FirstName, u.LastName, u.Nationality.Abbreviation),
                Id = u.Id
            });

            return new SelectList(users.OrderBy(u => u.FullName), "Id", "Fullname");
        }

        /// <summary>
        /// Retrieves the users that have the IHubPublishing role
        /// </summary>
        /// <param name="roles">Roles that contain the users</param>
        /// <returns>List of users that have the IHubPublishing role</returns>
        private List<iHubPublishingUserViewModel> RetrieveIHubUsers(IEnumerable<CmsGlobalRole> roles)
        {
            var users = new List<iHubPublishingUserViewModel>();
            var iHubUsers = roles
                .Where(r => r.Role == GlobalRole.iHubPublishing)
                .Select(r => new iHubPublishingUserViewModel
                {
                    iHubPublishingId = r.Id,
                    UserId = r.User.Id,
                    UserName = UserHelper.GetFullUserName(r.User)
                });
            return iHubUsers.ToList();
        }

        /// <summary>
        /// Returns a boolean value as to whether a user's participating entity  matches the id of a support staff
        /// </summary>
        /// <param name="user">the participating entity to compare against support staff</param>
        /// <returns>Boolean value indicating whether the participating entity provided is of a support staff entity.</returns>
        private bool HasSupportStaff(User user)
        {
            var participatingEntity = user.GetParticipatingEntity();
            var supportStaff = GetRepository<SupportStaff>().Get();
            var isSupportStaff = supportStaff.Any(u => u.Id == participatingEntity.Id);
            return isSupportStaff;
        }

        /// <summary>
        /// Retrieve the base user role id for a role, if it exists within the database
        /// </summary>
        /// <param name="role">Role to retrieve base user role id for</param>
        /// <param name="roles">List of roles to search for the base user role id </param>
        /// <returns>Base user role id for a role</returns>
        private int RetrieveUserRoleId(GlobalRole role, IEnumerable<CmsGlobalRole> roles)
        {
            var id = 0;
            var userRole = roles.Where(r => r.Role == role).FirstOrDefault();
            if (userRole != null)
            {
                id = userRole.Id;
            }
            return id;
        }

        /// <summary>
        /// Retrieve the username for a user that has a specific role
        /// Note - this is designed for a 1-to-1 relationship, meaning that
        /// One role can have one user
        /// </summary>
        /// <param name="role">Role to find the user for</param>
        /// <param name="roles">List of role associations currently within the system</param>
        /// <returns>String value of the user that owns the provided role - first and second name.</returns>
        private string RetrieveUserNameForRole(GlobalRole role, IEnumerable<CmsGlobalRole> roles)
        {
            var username = "";
            var retrievedRole = roles.Where(r => r.Role == role).FirstOrDefault();
            if (retrievedRole != null)
            {
                username = UserHelper.GetFullUserName(retrievedRole.User);
            }
            return username;
        }

        /// <summary>
        /// Retrieve the Id for a user that has a specific role
        /// Note - this is desigend for a 1-to-1 relationship, meaning that one role can have one user
        /// </summary>
        /// <param name="role">Role to find the user for</param>
        /// <param name="roles">List of role associations currently within the system</param>
        /// <returns>Id value of the user that owns the provided role</returns>
        private int RetrieveIdForRole(GlobalRole role, IEnumerable<CmsGlobalRole> roles)
        {
            var id = 0;
            var retrievedRole = roles.Where(r => r.Role == role).FirstOrDefault();
            if (retrievedRole != null)
            {
                id = retrievedRole.User.Id;
            }

            return id;
        }
    }
}