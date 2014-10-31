using System;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using System.Web.Security;
using Microsoft.SharePoint.Client;
using Nato.Cms.App.Web.AspNetMembership;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.SharePoint;
using User = Nato.Cms.Models.Domain.User;

namespace Nato.Cms.App.Web.Controllers
{
    public class UserController : StandardMvcControllerBase<IUserRepository, UserViewModel, User, int>
    {
        /// <summary>
        /// Repository to work with Group data.
        /// </summary>
        private readonly IGroupRepository m_groupRepository = default(IGroupRepository);

        /// <summary>
        /// Repository to work with Nation data.
        /// </summary>
        private readonly INationRepository m_nationRepository = default(INationRepository);

        /// <summary>
        /// Repository to work with NATO Rank/Title data.
        /// </summary>
        private readonly INatoRankTitleRepository m_natoRankTitleRepository = default(INatoRankTitleRepository);

        /// <summary>
        /// Repository to work with service data.
        /// </summary>
        private readonly IServiceRepository m_serviceRepository = default(IServiceRepository);

        /// <summary>
        /// Create a new AccountController and set repository members.
        /// </summary>
        /// <param name="userRepository"></param>
        /// <param name="groupRepository">Repository to use when working with Group data.</param>
        /// <param name="nationRepository">Repository to use when working with Nation data.</param>
        /// <param name="natoRankTitleRepository">Repository to use when working with NATO Rank or Title data.</param>
        /// <param name="serviceRepository">Repository to use when working with Service data.</param>
        public UserController(IUserRepository userRepository, IGroupRepository groupRepository, INationRepository nationRepository, INatoRankTitleRepository natoRankTitleRepository, IServiceRepository serviceRepository)
            : base(userRepository)
        {
            m_groupRepository = groupRepository;
            m_nationRepository = nationRepository;
            m_natoRankTitleRepository = natoRankTitleRepository;
            m_serviceRepository = serviceRepository;
        }

        /// <summary>
        /// Loads the Index view containing a list of Users.
        /// </summary>
        /// <returns>View containing User page.</returns>
        public ActionResult Index()
        {
            var users = PrimaryRepository.Get();
            return View("Index", users);
        }

        public ActionResult New()
        {
            return View("New", GetModelWithPopulatedSelectLists(new UserViewModel()));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public override ActionResult New(UserViewModel model)
        {
            ActionResult view;

            if (ModelState.IsValid)
            {

                try
                {
                    var entity = ConvertToDomainModel(model);

                    var user = new UserHelper(new MembershipService(), new ProfileService(), new UserRepository(new CmsDbContext("CmsContext")));
                    user.CreateUser(entity);

                    //var userName = model.LastName + model.FirstName.Substring(0, 1).ToUpper() + "01";
                    //MembershipCreateStatus aspCreateStatus;
                    //var newUser = Membership.CreateUser(userName, "B0rw3ll!", model.Email, "Question", "Answer", true, out aspCreateStatus);

                    //if (aspCreateStatus != MembershipCreateStatus.Success)
                    //{
                    //    throw new Exception("Unable to create user: " + aspCreateStatus);
                    //}

                    //entity.AspNetMembershipId = new Guid(newUser.ProviderUserKey.ToString());

                    //PrimaryRepository.Save(entity);

                    //var spHelper = new SharePointHelper((Cookie) Session[SharePointHelper.COOKIE_SESSION_VARIABLE]);
                    //var context = spHelper.GetContext();
                    
                    //var spUser = context.Web.EnsureUser(userName);
                    //context.Load(spUser);
                    //context.ExecuteQuery();
                    //spUser.IsSiteAdmin = true;
                    //spUser.Update();

                    //var groupCollection = context.Web.SiteGroups;
                    //context.Load(groupCollection);
                    //context.ExecuteQuery();

                    //var group = groupCollection.First(grp => grp.Title == "Development Site Members");
                    //context.Load(group);
                    //context.ExecuteQuery();

                    //var usrs = group.Users;
                    //context.Load(usrs);
                    //context.ExecuteQuery();

                    //var oSur = usrs.AddUser(spUser);
                    //context.Load(oSur);
                    //context.ExecuteQuery();

                    view = PrepareNewActionSuccessRedirect(model);
                }
                catch (Exception ex)
                {
                    view = PrepareNewView(model);
                    ModelState.AddModelError("", ex.Message);
                }
            }
            else
            {
                view = PrepareNewView(model);
            }

            return view;
        }

        protected override RedirectToRouteResult PrepareNewActionSuccessRedirect(UserViewModel model)
        {
            return RedirectToAction("Index");
        }

        protected override ActionResult PrepareNewView(UserViewModel model)
        {
            model = GetModelWithPopulatedSelectLists(model);
            return View(model);
        }

        protected override RedirectToRouteResult PrepareUpdateActionSuccessRedirect(UserViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override ActionResult PrepareUpdateView(UserViewModel model)
        {
            throw new NotImplementedException();
        }

        protected override User ConvertToDomainModel(UserViewModel viewModel)
        {
            var user = new User();

            var rankOrTitle = m_natoRankTitleRepository.Get(viewModel.NatoRankTitleId);
            user.NatoRankTitle = rankOrTitle;

            user.FirstName = viewModel.FirstName;
            user.LastName = viewModel.LastName;

            var nation = m_nationRepository.Get(viewModel.NationId);
            user.Nationality = nation;

            var service = m_serviceRepository.Get(viewModel.ServiceId);
            user.Service = service;

            user.NsnDsn = viewModel.NsnDsn;

            user.Organisation = viewModel.Organisation;
            user.Position = viewModel.Position;

            user.Email = viewModel.Email;
            user.AdditionalEmail = viewModel.AdditionalEmail;

            user.Phone = viewModel.Phone;
            user.Fax = viewModel.Fax;

            user.HouseNo = viewModel.HouseNo;
            user.Street = viewModel.Street;
            user.City = viewModel.City;
            user.State = viewModel.State;
            user.ZipCode = viewModel.ZipCode;
            user.Country = viewModel.Country;
            user.AdditionalAddressInfo = viewModel.AdditionalAddressInfo;

            return user;
        }

        protected override UserViewModel ConvertToViewModel(User entity)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Gets the User view model with the SelectLists filled with database data
        /// </summary>
        /// <returns>User view model with populated select lists</returns>
        private UserViewModel GetModelWithPopulatedSelectLists(UserViewModel model)
        {
            model.Groups = new SelectList(m_groupRepository.Get().OrderBy(group => group.Name), "Id", "Name");
            model.Nations = new SelectList(m_nationRepository.Get().OrderBy(nation => nation.Name), "Id", "Name");
            model.Services = new SelectList(m_serviceRepository.Get().OrderBy(service => service.Name), "Id", "Name");
            model.NatoRankTitles = new SelectList(m_natoRankTitleRepository.Get().OrderBy(rank => rank.Name), "Id", "Name");

            return model;
        }
    }
}