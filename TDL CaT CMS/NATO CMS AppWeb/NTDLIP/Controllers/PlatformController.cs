using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Microsoft.Ajax.Utilities;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.NTDLIP.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.NTDLIP;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.NTDLIP;

namespace Nato.Cms.App.Web.NTDLIP.Controllers
{
    /// <summary>
    /// Controller responsible NTDLIP main view
    /// </summary>
    public class PlatformController : Controller
    {
        private readonly NtdlipFacade _facade;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="facade">The facade this controller will use to interact with the database</param>
        public PlatformController(NtdlipFacade facade)
        {
            _facade = facade;
        }

        /// <summary>
        /// Index action for the controller
        /// </summary>
        /// <param name="groupId">Id of the group </param>
        /// <returns>Action result appropriate for the carried out action</returns>
        [RequireUserInGroup(3)]
        [GroupSideBar("groupId")]
        public ActionResult Index(int groupId)
        {

            MainViewModel model = CreateMainViewModel();

            var platforms = _facade.PlatformRepository.Get();
            model.TableModels = platforms.Select(p =>
                new PlatformDisplayTableViewModel
                {
                    Nation = p.Nation != null ? p.Nation.Name : "",
                    Platform = p.Name,
                    Service = p.Service != null ? p.Service.Name : "",
                    Version = p.Version ?? "",
                    Role = p.Role != null ? p.Role.Name : "",
                    RetirementYear = p.RetirementDate.HasValue ? p.RetirementDate.Value.ToString("yyyy") : ""
                }).OrderBy(p=>p.Nation).ToList();

            return View("../../NTDLIP/Views/Platform/Index",model);
        }

        /// <summary>
        /// Returns action 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireUserInGroup(3)]
        [GroupSideBar("groupId")]
        public ActionResult Index(SearchBarViewModel model,int groupId)
        {
            MainViewModel mainModel = CreateMainViewModel(model);


            var platforms = PlatformsMatchingSearchCriteria(model);

            mainModel.TableModels = platforms.Select(p =>
                new PlatformDisplayTableViewModel
                {
                    Nation = p.Nation != null ? p.Nation.Name : "",
                    Platform = p.Name,
                    Service = p.Service != null ? p.Service.Name : "",
                    Version = p.Version ?? "",
                    Role = p.Role != null ? p.Role.Name : "",
                    RetirementYear = p.RetirementDate.HasValue ? p.RetirementDate.Value.ToString("yyyy") : ""
                }).OrderBy(p=>p.Nation).ToList();

            return View("../../NTDLIP/Views/Platform/Index", mainModel);
        }


        /// <summary>
        /// Creates the main model used in the view model
        /// </summary>
        /// <param name="searchBarModel">Search bar model</param>
        /// <returns>Created main view model</returns>
        private MainViewModel CreateMainViewModel()
        {
           return CreateMainViewModel(new SearchBarViewModel());
        }
        
        /// <summary>
        /// Creates the main model used in the view model
        /// </summary>
        /// <param name="searchBarModel">Search bar model</param>
        /// <returns>Created main view model</returns>
        private MainViewModel CreateMainViewModel(SearchBarViewModel searchBarModel)
        {
            AddSelectListDataToSearchModel(searchBarModel);
            MainViewModel mainModel = new MainViewModel()
            {
                SearchModel = searchBarModel
            };
            return mainModel;
        }

        /// <summary>
        /// filter the platforms by filter parameters provided by the ViewModel
        /// </summary>
        /// <param name="platforms"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private IEnumerable<Platform> PlatformsMatchingSearchCriteria(SearchBarViewModel model)
        {
            var searchCriteria = BuildSearchCriteria(model);

            IEnumerable<Platform> platforms = default (IEnumerable<Platform>);

            if (searchCriteria==default(Specification<Platform>))
            {
                platforms = _facade.PlatformRepository.Get();
            }
            else
            {
               platforms =  _facade.PlatformRepository.Get(searchCriteria.Predicate);
            }
            return platforms;
        }

        private Specification<Platform> BuildSearchCriteria(SearchBarViewModel model)
        {
            var searchCriteriaBuilder = new SpecificationBuilder<Platform>();
            if (model.NationId != null)
            {
                searchCriteriaBuilder.AddAnd(p=>p.Nation.Id == model.NationId);
            }
            if (model.SearchText != null)
            {
                //TODO resolve this mess
                /*
                tempPlatforms = new List<Platform>();

                List<Platform> platformsWithRoles = platforms.Where(p => p.PlatformRoleId != null).ToList();
                tempPlatforms.AddRange(platformsWithRoles.Where(p => p.Role.Name.Contains(model.SearchText)));

                tempPlatforms.AddRange(platforms.Where(p => p.Name.Contains(model.SearchText)));

                List<Platform> platformsWithVersions = platforms.Where(p => p.Version != null).ToList();
                tempPlatforms.AddRange(platformsWithVersions.Where(p => p.Version.Contains(model.SearchText)));
                tempPlatforms.AddRange(platformsWithVersions.Where(p => p.Comment.Contains(model.SearchText)));

                platforms = AjaxMinExtensions.DistinctBy<Platform, int>(tempPlatforms, p => p.Id).ToList();
                 */ 
            }
            if (model.DataLinkServiceFrom != null)
            {
                //TODO Add once implementation details are stored correctly
                /*
                var dataLinkServiceFrom = new DateTime(model.DataLinkServiceFrom.Value, 1, 1);
                searchCriteriaBuilder.AddAnd(p=>p.StartDate>=dataLinkServiceFrom);
                 */ 
            }
            if (model.DataLinkServiceTo != null)
            {
                //TODO Add once implementation details are stored correctly
                /*
                var dataLinkServiceTo = new DateTime(model.DataLinkServiceTo.Value, 1, 1);
                searchCriteriaBuilder.AddAnd(p=>p.EndDate<=dataLinkServiceTo);                
                 */ 
            }
            if (model.SourceReleaseFrom != null)
            {
                searchCriteriaBuilder.AddAnd(p=>p.SourceReleaseDate>= model.SourceReleaseFrom);
            }
            if (model.SourceReleaseTo != null)
            {
                searchCriteriaBuilder.AddAnd(p => p.SourceReleaseDate <= model.SourceReleaseTo);            
            }
            if (model.DataLinkId != null)
            {
                var dataLinkPrioritiesForPlatform =
                    _facade.PlatformDataLinkPriorityRepository.Get(priority => priority.DataLink.Id == model.DataLinkId);
                //TODO And this mess!
                /*
                searchCriteriaBuilder.AddAnd(p=>p.);
                tempPlatforms = platformDataLinkPriorities.Where(p => platforms.Select(pl => pl.Id).Contains(p.PlatformId))
                    .Where(p => p.DataLinkId.Equals(model.DataLinkId)).Select(p => p.Platform).ToList();

                platforms = AjaxMinExtensions.DistinctBy<Platform, int>(tempPlatforms, p => p.Id).ToList();
                 * */
            }

            return searchCriteriaBuilder.ToSpecification();
        }

        /// <summary>
        /// Adds the data required for the select lists of the search bar to its view model
        /// </summary>
        /// <param name="searchModel">Model to populate</param>
        private void AddSelectListDataToSearchModel(SearchBarViewModel searchModel)
        {
            
            var nations = _facade.ParticipatingEntityRepository.Get<Nation>().OrderBy(n=>n.Name);
            searchModel.Nations = new SelectList(nations, "Id", "Name");

            var datalinks = _facade.DataLinkRepository.Get().OrderBy(dl=>dl.Name);
            searchModel.DataLinks = new SelectList(datalinks,"Id","Name"); 
        }
    }
}