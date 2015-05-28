using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.NTDLIP.Models;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain.NTDLIP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.NTDLIP.Controllers
{
    /// <summary>
    /// Controller for the management  of data links
    /// </summary>
    public class DataLinkController : CmsController
    {
        
        public DataLinkController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService) { }

       /// <summary>
       /// Returns view for managing of data links
       /// </summary>
       /// <returns>View for managing data links</returns>
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Returns view for the adding of a new data link
        /// </summary>
        /// <returns>View for the adding of a new data link</returns>
        [HttpGet]
        public ActionResult Add()
        {
            var model = NewDataLinkViewModel();
            return View("../../NTDLIP/Views/DataLink/Add", model);
        }

        /// <summary>
        /// Save a new data link to the database
        /// </summary>
        /// <param name="model">Model to save to the database</param>
        /// <returns></returns>
        [HttpPost]
        public ActionResult Add(DataLinkViewModel model)
        {
            if(ModelState.IsValid)
            {
                var dataLinkRepo = GetRepository<DataLink>();
                var domainModel = ConvertDataLinkViewToDomainModel(model);
                dataLinkRepo.Save(domainModel);
            }

            model.Categories = CreateCategoriesList();

            return View("../../NTDLIP/Views/DataLink/Add",model);
        }


        /// <summary>
        /// Convert a data link view model to a domain model
        /// </summary>
        /// <param name="model">View model to retrieve data from</param>
        /// <returns>Domain data link model</returns>
        private DataLink ConvertDataLinkViewToDomainModel(DataLinkViewModel model)
        {
            var category = GetRepository<DataLinkCategory>().Get(model.CategoryID);
            var domainModel = new DataLink(model.DataLinkName, category, model.DataLinkID);
            return domainModel;
        }

        /// <summary>
        /// Return a new Data Link View Model
        /// </summary>
        /// <returns>A new Data Link view Model</returns>
        private DataLinkViewModel NewDataLinkViewModel()
        {
            var model = new DataLinkViewModel();
            model.Categories = CreateCategoriesList();
            return model;
        }

        /// <summary>
        /// Return a new select list of categories
        /// </summary>
        /// <returns></returns>
        private SelectList CreateCategoriesList()
        {
            var categories = GetRepository<DataLinkCategory>().Get();
            return new SelectList(categories, "Id", "Name");
        }
	}
}