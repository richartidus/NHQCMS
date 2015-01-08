using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Linq;
using System.Net;
using Nato.Cms.Data.Repositories.RepositoryInterfaces;
using Nato.Cms.Models.Domain;
using System.Linq;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller responsible for Nation views
    /// </summary>
    [RequireSuperUser]
    public class NationController:Controller
    {
        /// <summary>
        /// Repository this controller will use to get community information
        /// </summary>
        private readonly RepositoryFacade _repositoryFacade = default(RepositoryFacade);

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="repositoryFacade"></param>
        public NationController(RepositoryFacade repositoryFacade)
        {
            _repositoryFacade = repositoryFacade;
        }

        /// <summary>
        /// Default action.
        /// </summary>
        /// <returns>Returns view with all nations</returns>      
        public ActionResult Index()
        {
            var nations = _repositoryFacade.ParticipatingEntityRepository.Get<Nation>().Select(nation => new NationViewModel
            {
                Id = nation.Id,
                Name = nation.Name,
                Abbreviation = nation.Abbreviation,
                ShortAbbreviation = nation.ShortAbbreviation,
                CommunityName = nation.Community.Name
            }).OrderBy(nation => nation.Name);
            return View("Index", nations);
        }

        /// <summary>
        /// Returns view with a form to create a new nation.
        /// </summary>
        /// <returns>View with a new nation form.</returns>
        [HttpGet]
        public ActionResult New()
        {
            var model = new NationViewModel();

            model.Communities = GetCommunitiesList(model.CommunityId);

            return View("New", model);
        }

        ///<summary>
        ///convert to NationViewModel
        ///</summary>
        ///<param name="nation"></param>
        ///<returns></returns>
        protected  NationViewModel ConvertToViewModel(Nation nation)
        {
            var model = new NationViewModel
            {
                Id = nation.Id,
                Name = nation.Name,
                Abbreviation = nation.Abbreviation,
                ShortAbbreviation = nation.ShortAbbreviation,
                CommunityId = nation.CommunityId
            };

            model.Communities = new SelectList(_repositoryFacade.CommunityRepository.Get(), "Id", "Name", model.CommunityId);
            return model;
        }

        /// <summary>
        /// Converts a NationViewModel to a Nation model.
        /// </summary>
        /// <param name="model">The ViewModel to convert from.</param>
        /// <returns>The resulting Nation model.</returns>
        protected  Nation ConvertToDomainModel(NationViewModel model)
        {
            var nation = new Nation(model.Name, model.Id)
            {
                Abbreviation = model.Abbreviation,
                ShortAbbreviation = model.ShortAbbreviation,
                CommunityId = model.CommunityId
            };

            return nation;
        }

        /// <summary>
        /// Get a SelectList of communities
        /// </summary>
        /// <param name="initialSelection">The option to be selected by default</param>
        /// <returns>A SelectList of communities</returns>
        private SelectList GetCommunitiesList(int initialSelection = 0)
        {
            var communityList = new SelectList(_repositoryFacade.CommunityRepository.Get(), "Id", "Name", initialSelection);
            return communityList;
        }

        /// <summary>
        /// Prepares a redirect action following successful creation of new entity in datastore
        /// </summary>
        /// <param name="model">Model that can be used in the redirect</param>
        /// <returns>Redirect to route action</returns>
        protected  RedirectToRouteResult PrepareNewActionSuccessRedirect(NationViewModel model)
        {
            return RedirectToAction("index");
        }

        /// <summary>
        /// Prepares a view for creating a new entity using the supplied view model
        /// </summary>
        /// <param name="model">The model to  use in the view</param>
        /// <returns>The prepared view</returns>
        protected  ActionResult PrepareNewView(NationViewModel model)
        {
            model.Communities = GetCommunitiesList(model.CommunityId);
            return View(model);
        }

        /// <summary>
        /// Prepares the redirect following successful update of an entity
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected  RedirectToRouteResult PrepareUpdateActionSuccessRedirect(NationViewModel model)
        {
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Prepares a view for updating an entity
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        protected  ActionResult PrepareUpdateView(NationViewModel model)
        {
            model.Communities = GetCommunitiesList(model.CommunityId);
            return View(model);
        }

        protected  ActionResult PrepareDeleteView(NationViewModel model)
        {
            var nation = _repositoryFacade.ParticipatingEntityRepository.Get<Nation>(model.Id);
            model.CommunityName = nation.Community.Name;

            return View(model);
        }

        protected  RedirectToRouteResult PrepareDeleteActionSuccessRedirect(NationViewModel model)
        {
            return RedirectToAction("Index");
        }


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
        public virtual ActionResult New([Bind(Exclude="Id")]NationViewModel model)
        {
            ActionResult view;

            if (ModelState.IsValid)
            {
                                           
                try
                {
                    var entity = ConvertToDomainModel(model);   
                    _repositoryFacade.ParticipatingEntityRepository.Save(entity);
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
                var entity = _repositoryFacade.ParticipatingEntityRepository.Get<Nation>(id);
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
        /// Updates an entity matching the id of the supplied view model with the new values supplied in the model
        /// </summary>
        /// <param name="model">Model with updated values</param>
        /// <returns>Action result appropriate to the result of the action</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public virtual ActionResult Update(NationViewModel model)
        {
            ActionResult returnView;

            if(ModelState.IsValid)
            {             
                try
                {
                    var entity = ConvertToDomainModel(model);
                    _repositoryFacade.ParticipatingEntityRepository.Save(entity);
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



        [HttpGet]
        public virtual ActionResult Delete(int id)
        {
            var view = default(ActionResult);
            var model = default(NationViewModel);

            try
            {
                var entity = _repositoryFacade.ParticipatingEntityRepository.Get<Nation>(id);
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
        public virtual ActionResult Delete(NationViewModel model)
        {
            var view = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var entity = ConvertToDomainModel(model);
                    _repositoryFacade.ParticipatingEntityRepository.Archive(entity.Id);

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
        /// Disposes of the object
        /// </summary>
        /// <param name="disposing"></param>
        protected override void Dispose(bool disposing)
        {
            if (m_disposed)
                return;

            if (disposing)
            {
                _repositoryFacade.ParticipatingEntityRepository.Dispose();
            }
            m_disposed = true;
            base.Dispose(disposing);
        }

    }
}