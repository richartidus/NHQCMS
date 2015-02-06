using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.NTDLIP.Models;
using Nato.Cms.Data.NTDLIP;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.NTDLIP.Controllers
{
    public class MainViewController : Controller
    {
        private readonly NTDLIPFacade _facade;

        public MainViewController(NTDLIPFacade facade)
        {
            _facade = facade;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [RequireUserInGroup(3)]
        [GroupSideBar("groupId")]
        public ActionResult Index(int groupId)
        {
            MainViewModel model = new MainViewModel();
            SearchBarViewModel searchModel = new SearchBarViewModel();
            
            Dictionary<int, string> dictionary = _facade.ParticipatingEntityRepository.Get<Nation>().ToDictionary(k => k.Id, v => v.Name);

            searchModel.Nations = dictionary;

            dictionary = _facade.DataLinkRepository.Get().ToDictionary(k => k.Id, v => v.Name);

            searchModel.DataLinks = dictionary;

            model.SearchModel = searchModel;
            var platforms = _facade.PlatformRepository.Get();
            model.TableModels = platforms.Select(p =>
                new PlatformDisplayTableViewModel
                {
                    Nation = p.Nation != null ? p.Nation.Name : "",
                    Platform = p.Name,
                    Service = p.Service != null ? p.Service.Name : "",
                    Version = p.Version != null ? p.Version.Name : "",
                    Role = p.Role != null ? p.Role.Name : "",
                    RetirementYear = p.RetirementDate.HasValue ? p.RetirementDate.Value.ToString("yyyy") : ""
                }).ToList();

            return View("../../NTDLIP/Views/MainView/Index",model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireUserInGroup(3)]
        [GroupSideBar("groupId")]
        public ActionResult SearchBar(SearchBarViewModel model)
        {
            return PartialView("../../NTDLIP/Views/Shared/_SearchBarPartial");
        }
    }
}