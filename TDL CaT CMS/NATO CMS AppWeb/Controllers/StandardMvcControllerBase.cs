using System;
using System.Net;
using System.Web.Mvc;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Common.Logging;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Base class containing common functionality for standard controllers in the CMS
    /// </summary>
    /// <typeparam name="TViewModel">View model type the controller uses</typeparam>
    /// <typeparam name="TEntity">Entity type the controller uses</typeparam>
    public abstract class StandardMvcControllerBase<TViewModel,TEntity> : CmsController
        where TEntity : DataStoreEntityBase
    {
        /// <summary>
        /// Has this been disposed
        /// </summary>
        private bool m_disposed = false;

        /// <summary>
        /// Contains the Id of a new entity that was saved.
        /// </summary>
        protected int NewEntityId { get; set; }

        /// <summary>
        /// Action for creating a new object of type <see cref="TEntity"/> in the datastore
        /// </summary>
        /// <param name="model">Model containing details of new entity</param>
        /// <returns>Action result</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult New([Bind(Exclude="Id")]TViewModel model)
        {
            ActionResult view;

            if (ModelState.IsValid)
            {
                                           
                try
                {
                    var entity = ConvertToDomainModel(model);   
                    GetRepository<TEntity>().Save(entity);
                    NewEntityId = entity.Id;
                    view = PrepareNewActionSuccessRedirect(model);
                }
                catch (Exception ex)
                {
                    view = PrepareNewView(model);
                    ModelState.AddModelError("",ex.Message);
                }
            }
            else
            {
                view = PrepareNewView(model);
            }
            return view;
        }

        /// <summary>
        /// Returns a view for updating an entity
        /// </summary>
        /// <param name="id">Id of the entity to update</param>
        /// <returns></returns>
        [HttpGet]
        public virtual ActionResult Update(int id)
        {
            ActionResult view;
            try
            {
                var entity = GetRepository<TEntity>().Get(id);
                var model = ConvertToViewModel(entity);
                view = PrepareUpdateView(model);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.NotFound);
            }
            return view;
        }

        /// <summary>
        /// Prepares a redirect action following successful creation of new entity in datastore
        /// </summary>
        /// <param name="model">Model that can be used in the redirect</param>
        /// <returns>Redirect to route action</returns>
        protected abstract RedirectToRouteResult PrepareNewActionSuccessRedirect(TViewModel model);

        /// <summary>
        /// Prepares a view for creating a new entity using the supplied view model
        /// </summary>
        /// <param name="model">The model to  use in the view</param>
        /// <returns>The prepared view</returns>
        protected abstract ActionResult PrepareNewView(TViewModel model);

        /// <summary>
        /// Updates an entity matching the id of the supplied view model with the new values supplied in the model
        /// </summary>
        /// <param name="model">Model with updated values</param>
        /// <returns>Action result appropriate to the result of the action</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult Update(TViewModel model)
        {
            ActionResult returnView;

            if(ModelState.IsValid)
            {             
                try
                {
                    var entity = ConvertToDomainModel(model);
                    GetRepository<TEntity>().Save(entity);
                    returnView = PrepareUpdateActionSuccessRedirect(model);
                }
                catch(Exception ex)
                {
                    returnView = PrepareUpdateView(model);
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            else
            {
                returnView =  PrepareUpdateView(model);
            }
            return returnView;
        }

        /// <summary>
        /// Prepares a view for deleting an entity using the supplied view model.
        /// </summary>
        /// <param name="model">The model to use in the view.</param>
        /// <returns>The prepared view.</returns>
        protected abstract ActionResult PrepareDeleteView(TViewModel model);

        /// <summary>
        /// Prepares a redirect action following successful deletion of an entity in the data store.
        /// </summary>
        /// <param name="model">Model that can be used in the redirect.</param>
        /// <returns>Redirect to route action.</returns>
        protected abstract RedirectToRouteResult PrepareDeleteActionSuccessRedirect(TViewModel model);

        /// <summary>
        /// Gets a generic view for deleting an entity.
        /// </summary>
        /// <param name="id">ID of the entity to delete.</param>
        /// <returns>View containing delete confirmation message.</returns>
        [HttpGet]
        public virtual ActionResult Delete(int id)
        {
            var view = default(ActionResult);
            var model = default(TViewModel);

            try
            {
                var entity = GetRepository<TEntity>().Get(id);
                model = ConvertToViewModel(entity);

                view = PrepareDeleteView(model);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.NotFound);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                view = PrepareDeleteView(model);
            }

            return view;
        }

        /// <summary>
        /// Deletes an entity from the database.
        /// </summary>
        /// <param name="model">Entity to delete.</param>
        /// <returns>Redirect to success on success, or view with error on failure.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult Delete(TViewModel model)
        {
            var view = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var entity = ConvertToDomainModel(model);              
                    GetRepository<TEntity>().Archive(entity);
                    view = PrepareDeleteActionSuccessRedirect(model);
                }
                catch (EntityNotFoundException)
                {
                    view = new HttpStatusCodeResult(HttpStatusCode.NotFound);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                    view = PrepareDeleteView(model);
                }
            }
            else
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return view;
        }

        /// <summary>
        /// Prepares the redirect following successful update of an entity
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected abstract RedirectToRouteResult PrepareUpdateActionSuccessRedirect(TViewModel model);

        /// <summary>
        /// Prepares a view for updating an entity
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected abstract ActionResult PrepareUpdateView(TViewModel model);

        /// <summary>
        /// Disposes of the object
        /// </summary>
        /// <param name="disposing"></param>
        protected override void Dispose(bool disposing)
        {
            if (m_disposed)
                return;

            if (disposing)
            {
                UnitOfWork.Dispose();
            }
            m_disposed = true;
            base.Dispose(disposing);
        }

        /// <summary>
        /// Standard constructor
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Primary controller repository</param>
        /// <param name="membershipService">Membership service to use for working with ASP.NET users.</param>
        /// <param name="profileService">Membership service to use for working with ASP.NET profiles.</param>
        protected StandardMvcControllerBase(
            ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService) { }

        /// <summary>
        /// Converts the view model into the entity
        /// </summary>
        /// <param name="viewModel">View model to convert</param>
        /// <returns>Converted entity </returns>
        protected abstract TEntity ConvertToDomainModel(TViewModel viewModel);

        /// <summary>
        /// Converts the entity into a view model
        /// </summary>
        /// <param name="entity">Entity to convert</param>
        /// <returns>Converted view model</returns>
        protected abstract TViewModel ConvertToViewModel(TEntity entity);

    }
}
