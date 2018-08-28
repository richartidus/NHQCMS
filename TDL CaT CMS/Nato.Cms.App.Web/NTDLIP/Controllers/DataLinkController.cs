using System;
using System.Collections.Generic;
using System.Web.Mvc;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.NTDLIP.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.NTDLIP;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.NTDLIP.Controllers
{
    /// <summary>
    /// Controller for the management of <see cref="DataLink"/>.
    /// </summary>
    public class DataLinkController : CmsController
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DataLinkController"/> class.
        /// </summary>
        /// <param name="logger">The <see cref="ILogger"/> for the <see cref="DataLinkController"/>.</param>
        /// <param name="unitOfWork">The <see cref="UnitOfWork"/> for the <see cref="DataLinkController"/>.</param>
        public DataLinkController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
        }

        /// <summary>
        /// Returns view for managing of <see cref="DataLink"/>s.
        /// </summary>
        /// <returns>View for managing <see cref="DataLink"/>s.</returns>
        [HttpGet]
        [TdlCatGroupSideBar]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        public ActionResult Manage()
        {
            var dataLinkRepository = GetRepository<DataLink>();
            var dataLinks = dataLinkRepository.Get();
            var dataViewModels = new List<DataLinkViewModel>();

            foreach (var dataLink in dataLinks)
            {
                var viewModel = ConvertDataLinkToViewModel(dataLink);
                dataViewModels.Add(viewModel);
            }

            return View(
                "../../NTDLIP/Views/DataLink/Manage",
                dataViewModels);
        }

        /// <summary>
        /// Returns a view for the editing of a single <see cref="DataLink"/>.
        /// </summary>
        /// <param name="dataLinkId">Id of the <see cref="DataLink"/> to be edited.</param>
        /// <returns>A view with a model.</returns>
        [HttpGet]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        [TdlCatGroupSideBar]
        public ActionResult Edit(int dataLinkId)
        {
            var dataLinkRepo = GetRepository<DataLink>();
            var dataLink = dataLinkRepo.Get(dataLinkId);
            var viewModel = ConvertDataLinkToViewModel(dataLink);
            viewModel.Categories = CreateCategoriesList();
            return View("../../NTDLIP/Views/DataLink/Edit", viewModel);
        }

        /// <summary>
        /// The method for modifying a <see cref="DataLink"/>.
        /// </summary>
        /// <param name="model">The model to pass through.</param>
        /// <returns>The <see cref="Manage"/> view.</returns>
        [HttpPost]
        [TdlCatGroupSideBar]
        [ValidateAntiForgeryToken]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        public ActionResult Edit(DataLinkViewModel model)
        {
            var returnView = default(ActionResult);
            var dataLinkRepo = GetRepository<DataLink>();
            if (ModelState.IsValid)
            {
                var domainModel = ConvertDataLinkViewToDomainModel(model);
                dataLinkRepo.Save(domainModel);
                returnView = RedirectToAction("Manage", new { @groupId = 3 });
            }

            return returnView;
        }

        /// <summary>
        /// Return the DeleteConfirmation view for a <see cref="DataLink"/>.
        /// </summary>
        /// <param name="dataLinkId"><see cref="DataLink"/> to display confirmation page for.</param>
        /// <returns>Delete view for <see cref="DataLink"/>.</returns>
        [HttpGet]
        [TdlCatGroupSideBar]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        public ActionResult Delete(int dataLinkId)
        {
            var dataLinkRepo = GetRepository<DataLink>();
            var dataLink = dataLinkRepo.Get(dataLinkId);
            var viewModel = ConvertDataLinkToViewModel(dataLink);
            return View("../../NTDLIP/Views/DataLink/Delete", viewModel);
        }

        /// <summary>
        /// Deletes <see cref="DataLink"/> and redirects the user to the <see cref="Manage"/> view.
        /// </summary>
        /// <param name="model">Model containing data required to delete <see cref="DataLink"/>.</param>
        /// <returns>Manage view.</returns>
        [HttpPost]
        [TdlCatGroupSideBar]
        [ValidateAntiForgeryToken]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        public ActionResult Delete(DataLinkViewModel model)
        {
            var dataLinkRepo = GetRepository<DataLink>();
            dataLinkRepo.Delete(model.DataLinkId);
            return RedirectToAction("Manage");
        }

        /// <summary>
        /// Returns view for the adding of a new <see cref="DataLink"/>.
        /// </summary>
        /// <returns>View for the adding of a new <see cref="DataLink"/>.</returns>
        [HttpGet]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        [TdlCatGroupSideBar]
        public ActionResult Add()
        {
            var model = NewDataLinkViewModel();
            return View("../../NTDLIP/Views/DataLink/Add", model);
        }

        /// <summary>
        /// Save a new <see cref="DataLink"/> to the database.
        /// </summary>
        /// <param name="model">Model to save to the database.</param>
        /// <returns>A view.</returns>
        [HttpPost]
        [TdlCatGroupSideBar]
        [ValidateAntiForgeryToken]
        [RequireInTdlCatWithPermission(Permission.NtdlipDataLinkManagement)]
        public ActionResult Add(DataLinkViewModel model)
        {
            var returnView = default(ActionResult);
            if (ModelState.IsValid)
            {
                var dataLinkRepo = GetRepository<DataLink>();
                var domainModel = ConvertDataLinkViewToDomainModel(model);
                dataLinkRepo.Save(domainModel);
                returnView = RedirectToAction("Manage");
            }

            model.Categories = CreateCategoriesList();

            return returnView;
        }

        /// <summary>
        /// Convert a <see cref="DataLinkViewModel"/> to a <see cref="DataLinkImplementationDetail"/>.
        /// </summary>
        /// <param name="model"><see cref="DataLinkViewModel"/> to retrieve data from.</param>
        /// <returns><see cref="DataLinkImplementationDetail"/>.</returns>
        private DataLink ConvertDataLinkViewToDomainModel(DataLinkViewModel model)
        {
            var category = GetRepository<DataLinkCategory>().Get(model.CategoryId);
            var domainModel = new DataLink(model.DataLinkName, category, model.DataLinkId);
            domainModel.CategoryId = category.Id;
            return domainModel;
        }

        /// <summary>
        /// Converts a <see cref="DataLink"/> to a <see cref="DataLinkViewModel"/> to be displayed within the view.
        /// </summary>
        /// <param name="dataLink"><see cref="DataLink"/> to convert to a <see cref="DataLinkViewModel"/>.</param>
        /// <returns><see cref="DataLinkViewModel"/>.</returns>
        private DataLinkViewModel ConvertDataLinkToViewModel(DataLink dataLink)
        {
            var viewModel = new DataLinkViewModel()
            {
                DataLinkId = dataLink.Id,
                DataLinkName = dataLink.Name
            };

            if (dataLink.CategoryId != null)
            {
                var categoryId = Convert.ToInt32(dataLink.CategoryId);
                var category = GetRepository<DataLinkCategory>().Get(categoryId);
                viewModel.CategoryId = category.Id;
                viewModel.CategoryName = category.Name;
            }
            else
            {
                viewModel.CategoryName = "N/A";
            }

            return viewModel;
        }

        /// <summary>
        /// Return a new <see cref="DataLinkViewModel"/>.
        /// </summary>
        /// <returns>A new <see cref="DataLinkViewModel"/>.</returns>
        private DataLinkViewModel NewDataLinkViewModel()
        {
            var model = new DataLinkViewModel();
            model.Categories = CreateCategoriesList();
            return model;
        }

        /// <summary>
        /// Return a new <see cref="SelectList"/> of categories.
        /// </summary>
        /// <returns>A <see cref="SelectList"/>.</returns>
        private SelectList CreateCategoriesList()
        {
            var categories = GetRepository<DataLinkCategory>().Get();
            return new SelectList(categories, "Id", "Name");
        }
    }
}
