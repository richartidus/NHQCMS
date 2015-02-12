using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Microsoft.Ajax.Utilities;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.NTDLIP.Models;
using Nato.Cms.Data.NTDLIP;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.NTDLIP;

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
            MainViewModel model = new MainViewModel {SearchModel = PopulateSearchModel(new SearchBarViewModel())};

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
                }).OrderBy(p=>p.Nation).ToList();

            return View("../../NTDLIP/Views/MainView/Index",model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireUserInGroup(3)]
        [GroupSideBar("groupId")]
        public ActionResult Index(SearchBarViewModel model,int groupId)
        {
            MainViewModel mainModel = new MainViewModel {SearchModel = PopulateSearchModel(model)};


            var platforms = _facade.PlatformRepository.Get();

            mainModel.TableModels = FilterPlatforms(platforms.ToList(), model).Select(p =>
                new PlatformDisplayTableViewModel
                {
                    Nation = p.Nation != null ? p.Nation.Name : "",
                    Platform = p.Name,
                    Service = p.Service != null ? p.Service.Name : "",
                    Version = p.Version != null ? p.Version.Name : "",
                    Role = p.Role != null ? p.Role.Name : "",
                    RetirementYear = p.RetirementDate.HasValue ? p.RetirementDate.Value.ToString("yyyy") : ""
                }).OrderBy(p=>p.Nation).ToList();

            return View("../../NTDLIP/Views/MainView/Index",mainModel);
        }

        /// <summary>
        /// filter the platforms by filter parameters provided by the ViewModel
        /// </summary>
        /// <param name="platforms"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private IEnumerable<Platform> FilterPlatforms(List<Platform> platforms,SearchBarViewModel model)
        {
            List<Platform> tempPlatforms;
            List<PlatformDataLinkPriority> platformDataLinkPriorities = _facade.PlatformDataLinkPriorityRepository.Get().ToList();

            if (model.NationId != null)
            {
                tempPlatforms = platforms.Where(p => p.NationId.Equals(model.NationId)).ToList();
                platforms = tempPlatforms;
            }
            if (model.SearchText != null)
            {
                tempPlatforms = new List<Platform>();

                List<Platform> platformsWithRoles = platforms.Where(p => p.PlatformRoleId != null).ToList();
                tempPlatforms.AddRange(platformsWithRoles.Where(p => p.Role.Name.Contains(model.SearchText)));

                tempPlatforms.AddRange(platforms.Where(p=>p.Name.Contains(model.SearchText)));

                List<Platform> platformsWithVersions = platforms.Where(p => p.VersionId != null).ToList();
                tempPlatforms.AddRange(platformsWithVersions.Where(p=>p.Version.Name.Contains(model.SearchText)));
                tempPlatforms.AddRange(platformsWithVersions.Where(p=>p.Version.Comment.Contains(model.SearchText)));

                platforms = tempPlatforms.DistinctBy(p => p.Id).ToList();
            }
            if (model.ServiceFrom != null)
            {
                tempPlatforms = platformDataLinkPriorities.Where(p => platforms.Select(pl => pl.Id).Contains(p.PlatformId))
                        .Where(p => p.StartDate <= DateTime.Parse(string.Format("01/01/{0}", model.ServiceFrom))).Select(p => p.Platform).ToList();

                platforms = tempPlatforms.DistinctBy(p => p.Id).ToList();
            }
            if (model.ServiceTo != null)
            {
                tempPlatforms = platformDataLinkPriorities.Where(p => platforms.Select(pl => pl.Id).Contains(p.PlatformId))
                        .Where(p => p.EndDate >= DateTime.Parse(string.Format("01/01/{0}", model.ServiceTo))).Select(p => p.Platform).ToList();

                platforms = tempPlatforms.DistinctBy(p => p.Id).ToList();
            }
            if (model.ReleaseFrom != null)
            {
                tempPlatforms = platforms.Where(p => p.SourceReleaseDate >= model.ReleaseFrom).ToList();

                platforms = tempPlatforms;
            }
            if (model.ReleaseTo != null)
            {
                tempPlatforms = platforms.Where(p => p.SourceReleaseDate <= model.ReleaseTo).ToList();

                platforms = tempPlatforms;
            }
            if (model.DataLinkId != null)
            {
                tempPlatforms = platformDataLinkPriorities.Where(p => platforms.Select(pl => pl.Id).Contains(p.PlatformId))
                        .Where(p => p.DataLinkId.Equals(model.DataLinkId)).Select(p => p.Platform).ToList();

                platforms = tempPlatforms.DistinctBy(p=>p.Id).ToList();
            }

            return platforms;
        }

        private SearchBarViewModel PopulateSearchModel(SearchBarViewModel model)
        {
            SearchBarViewModel searchModel = model;

            Dictionary<int, string> dictionary = _facade.ParticipatingEntityRepository.Get<Nation>().OrderBy(n=>n.Name).ToDictionary(k => k.Id, v => v.Name);

            searchModel.Nations = dictionary;

            dictionary = _facade.DataLinkRepository.Get().ToDictionary(k => k.Id, v => v.Name);

            searchModel.DataLinks = dictionary;

            return searchModel;
        }
    }
}