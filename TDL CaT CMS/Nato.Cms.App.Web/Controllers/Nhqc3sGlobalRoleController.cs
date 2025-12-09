using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Converters;
using Nato.Cms.App.Web.Models.Nhqc3sGlobalRoles;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.DGWMWorkflow;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DGWM.Interfaces;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for handling request for Nhqc3s global role management
    /// </summary>
    public class Nhqc3sGlobalRoleController : CmsController
    {
        /// <summary>
        /// Service for interaction with <see cref="DgwmWorkflow"/> entities.
        /// </summary>
        private readonly IDgwmWorkflowService _dgwmWorkflowService;

        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sGlobalRoleController"/> class.
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Primary controller repository</param>
        /// <param name="dgwmWorkflowService">Service for interaction with <see cref="DgwmWorkflow"/> entities.</param>
        public Nhqc3sGlobalRoleController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IDgwmWorkflowService dgwmWorkflowService)
            : base(logger, unitOfWork)
        {
            _dgwmWorkflowService = dgwmWorkflowService
                ?? throw new ArgumentNullException(nameof(dgwmWorkflowService), "Cannot be null.");
        }

        /*
        /// <summary>
        /// Returns a view for viewing the cms-wide roles within the system.
        /// </summary>
        /// <returns>A view for viewing the cms-wide roles within the system.</returns>
        [HttpGet]
        [RequireIsNatoSupportStaff]

        public ActionResult Index()
        {
            var globalRoles = GetRepository<Nhqc3sGlobalRole>().Get()
                .Select(role => new Nhqc3sGlobalRoleItemViewModel(role));

            return View("Index", globalRoles);
        }
        */

        /*
        /// <summary>
        /// Returns a view for managing the cms-wide roles within the system
        /// </summary>
        /// <returns>A view for managing the cms-wide roles within the system</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Manage()
        {
            var roles = GetRepository<Nhqc3sGlobalRole>().Get();
            var viewModel = ConvertRolesToManageViewModel(roles);
            return View(viewModel);
        }
        */

        /*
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
            var role =
                GetRepository<Nhqc3sGlobalRole>()
                    .Get(r => r.UserId == userToDelete && r.Role == GlobalRole.iHubPublishing)
                    .FirstOrDefault();
            if (role != null)
            {
                GetRepository<Nhqc3sGlobalRole>().Delete(role.Id);
            }

            var globalRoles = GetRepository<Nhqc3sGlobalRole>().Get();
            var iHubUsers = RetrieveIHubUsers(globalRoles);
            returnView = PartialView("~/Views/Nhqc3sGlobalRole/_IHubPublishing.cshtml", iHubUsers);
            return returnView;
        }
        */

        /*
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
            var roleRepo = GetRepository<Nhqc3sGlobalRole>();
            var user = GetRepository<User>().Get(userToAdd);
            if (user != null)
            {
                var globalRoles = roleRepo.Get();
                var ihubUsers = RetrieveIHubUsers(globalRoles);
                if (!ihubUsers.Any(u => u.UserId == user.Id))
                {
                    var newRole = new Nhqc3sGlobalRole()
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
            returnView = PartialView("~/Views/Nhqc3sGlobalRole/_IHubPublishing.cshtml", iHubUsers);
            return returnView;
        }
        */

        /*
        /// <summary>
        /// Post action for updating roles within the Global Role Management
        /// </summary>
        /// <param name="viewModel">View Model containing the roles to be updated</param>
        /// <returns>Management view, containg the success and error messages where necessary </returns>
        [HttpPost]
        [RequireSuperUser]
        public ActionResult Manage(Nhqc3sGlobalRoleManageViewModel viewModel)
        {
            viewModel.SaveSuccess = false;
            var roleRepo = GetRepository<Nhqc3sGlobalRole>();
            if (ModelState.IsValid)
            {
                var converter = new Nhqc3sGlobalRoleConverter();
                var roleDomainModels = converter.ToDomainModel(viewModel);
                foreach (var role in roleDomainModels)
                {
                    if (role.UserId != null)
                    {
                        roleRepo.Save(role);
                        viewModel.SaveSuccess = true;
                    }
                }

                _dgwmWorkflowService.UpdateGlobalNhqc3sRoles();
            }

            var returnViewModel = ConvertRolesToManageViewModel(roleRepo.Get());
            returnViewModel.Users = GetUsersSelectList();
            returnViewModel.SaveSuccess = viewModel.SaveSuccess;
            ModelState.Clear(); // Needed to return correct user role ids
            return View(returnViewModel);
        }
        */

        /// <summary>
        /// Convert a list of roles to a manage view model
        /// </summary>
        /// <param name="roles">Roles to convert to a manage view model</param>
        /// <returns>A manage view model</returns>
        private Nhqc3sGlobalRoleManageViewModel ConvertRolesToManageViewModel(IEnumerable<Nhqc3sGlobalRole> roles)
        {
            var globalRoles = GetRepository<Nhqc3sGlobalRole>().Get();
            var manageViewModel = new Nhqc3sGlobalRoleManageViewModel()
            {
                DeputyDirectoryUserRoleId = RetrieveUserRoleId(GlobalRole.DeputyDirector, globalRoles),
                DeputyDirectorId = RetrieveIdForRole(GlobalRole.DeputyDirector, globalRoles),
                ChairmanUserRoleId = RetrieveUserRoleId(GlobalRole.NationalCoViceChairman, globalRoles),
                ChairmanId = RetrieveIdForRole(GlobalRole.NationalCoViceChairman, globalRoles),
                DirectorUserRoleId = RetrieveUserRoleId(GlobalRole.Director, globalRoles),
                DirectorUserId = RetrieveIdForRole(GlobalRole.Director, globalRoles),
                IHubUsers = RetrieveIHubUsers(globalRoles),
                Users = GetUsersSelectList(),
                DgimsUserRoleId = RetrieveUserRoleId(GlobalRole.Dgims, globalRoles),
                DgimsId = RetrieveIdForRole(GlobalRole.Dgims, globalRoles)
            };

            return manageViewModel;
        }

        /// <summary>
        /// Build the Select List for the Users drop down list
        /// </summary>
        /// <returns>Select list of users for the Users drop down list</returns>
        private SelectList GetUsersSelectList()
        {
            var users = GetRepository<User>().Get()
                .Where(HasSupportStaff)
                .Select(
                    u => new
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
        private List<iHubPublishingUserViewModel> RetrieveIHubUsers(IEnumerable<Nhqc3sGlobalRole> roles)
        {
            var users = new List<iHubPublishingUserViewModel>();
            var iHubUsers = roles
                .Where(r => r.Role == GlobalRole.iHubPublishing)
                .Select(
                    r => new iHubPublishingUserViewModel
                    {
                        iHubPublishingId = r.Id,
                        UserId = r.User.Id,
                        UserName = UserHelper.GetFullUserName(r.User),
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
            var participatingEntity = user.GetUserOwner();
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
        private int RetrieveUserRoleId(GlobalRole role, IEnumerable<Nhqc3sGlobalRole> roles)
        {
            var id = 0;
            var userRole = roles.FirstOrDefault(r => r.Role == role);
            if (userRole != null)
            {
                id = userRole.Id;
            }

            return id;
        }

        /// <summary>
        /// Retrieve the Id for a user that has a specific role
        /// Note - this is desigend for a 1-to-1 relationship, meaning that one role can have one user
        /// </summary>
        /// <param name="role">Role to find the user for</param>
        /// <param name="roles">List of role associations currently within the system</param>
        /// <returns>Id value of the user that owns the provided role</returns>
        private int? RetrieveIdForRole(GlobalRole role, IEnumerable<Nhqc3sGlobalRole> roles)
        {
            int? id = 0;
            var retrievedRole = roles.FirstOrDefault(r => r.Role == role);
            if (retrievedRole != null)
            {
                id = retrievedRole.UserId;
            }

            return id;
        }
    }
}
