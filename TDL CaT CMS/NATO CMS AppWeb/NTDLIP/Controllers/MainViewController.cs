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

        [RequireUserInGroup(3)]
        [GroupSideBar("groupId")]
        public ActionResult Index(int groupId)
        {
            MainViewModel model = new MainViewModel();
            SearchBarViewModel searchModel=new SearchBarViewModel();

            Dictionary<int, string> dictionary = _facade.ParticipatingEntityRepository.Get<Nation>().ToDictionary(k => k.Id, v => v.Name);

            searchModel.Nations = dictionary;

            dictionary = _facade.DataLinkRepository.Get().ToDictionary(k => k.Id, v => v.Name);

            searchModel.DataLinks = dictionary;

            model.SearchModel = searchModel;

            return View("../../NTDLIP/Views/MainView/Index",model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SearchBar(SearchBarViewModel model)
        {
            return PartialView("../../NTDLIP/Views/Shared/_SearchBarPartial");
        }
    }
}