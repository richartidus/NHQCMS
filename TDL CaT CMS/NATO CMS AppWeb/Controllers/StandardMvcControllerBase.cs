using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.ModelBinding;
using System.Web.Mvc;
using System.Web.UI.WebControls;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Models.Domain;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Base class containing common functionality for standard controllers in the CMS
    /// </summary>
    /// <typeparam name="TPrimaryRepository">The primary repository type the controller uses</typeparam>
    /// <typeparam name="TViewModel">View model type the controller uses</typeparam>
    /// <typeparam name="TEntity">Entity type the controller uses</typeparam>
    /// <typeparam name="TId">Type of the unique identifier for both the entity and view model</typeparam>
    public abstract class StandardMvcControllerBase<TViewModel,TEntity> : Controller
        where TEntity: DataStoreEntityBase
    {
        /// <summary>
        /// Primary repository the controller uses 
        /// </summary>
        public readonly UnitOfWork UnitOfWork;

        /// <summary>
        /// Has this been disposed
        /// </summary>
        private bool m_disposed = false;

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
                    GetRepository().Save(entity);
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
        /// Returns a repository for entity for specified Type
        /// </summary>
        /// <returns></returns>
        protected GenericRepository<TEntity> GetRepository()
        {
            var repository = UnitOfWork.GetRepository<TEntity>();
            return repository;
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
                var entity = GetRepository().Get(id);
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
                    GetRepository().Save(entity);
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

        protected abstract ActionResult PrepareDeleteView(TViewModel model);
        protected abstract RedirectToRouteResult PrepareDeleteActionSuccessRedirect(TViewModel model);

        [HttpGet]
        public virtual ActionResult Delete(int id)
        {
            var view = default(ActionResult);
            var model = default(TViewModel);

            try
            {
                var entity = GetRepository().Get(id);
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
                    GetRepository().Archive(entity.Id);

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
        /// <param name="primaryRepository">Primary controller repository</param>
        protected StandardMvcControllerBase(UnitOfWork unitOfWork)
        {
            UnitOfWork = unitOfWork;
        }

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
