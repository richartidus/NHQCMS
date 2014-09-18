using Nato.Cms.App.Web.Models;
using Nato.Cms.Data;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for Releasability actions
    /// </summary>
    public class ReleasabilityController : Controller
    {
        /// <summary>
        /// Repository this controller will use
        /// </summary>
        private readonly IReleasabilityRepository m_releasabilityRepository = default(IReleasabilityRepository);

        /// <summary>
        /// Repository this controller will use to get community information
        /// </summary>
        private readonly ICommunityRepository m_communityRepository = default(ICommunityRepository);

        /// <summary>
        /// Repository this controller will use to get nation information
        /// </summary>
        private readonly INationRepository m_nationRepository = default(INationRepository);

        /// <summary>
        /// Create the controller with the passed repositories
        /// </summary>
        /// <param name="releasabilityRepository">Repository for the Releasability model</param>
        /// <param name="communityRepository">Repository for the Community model</param>
        /// <param name="nationRepository">Repository for the Nation model</param>
        public ReleasabilityController(IReleasabilityRepository releasabilityRepository, ICommunityRepository communityRepository, INationRepository nationRepository)
        {
            m_releasabilityRepository = releasabilityRepository;
            m_communityRepository = communityRepository;
            m_nationRepository = nationRepository;
        }

        /// <summary>
        /// Gets the Index view.
        /// </summary>
        /// <returns>View containing the Index page.</returns>
        public ActionResult Index()
        {
            return View("Index", m_releasabilityRepository.Get());
        }

        /// <summary>
        /// Gets the New view.
        /// </summary>
        /// <returns>View containing the New page.</returns>
        public ActionResult New()
        {
            var viewModel = new ReleasabilityViewModel();

            viewModel.CommunitiesList = CommunitiesToCheckableList(m_communityRepository.Get().OrderBy(community => community.Name).ToList());
            viewModel.NationsList = NationsToCheckableList(m_nationRepository.Get().OrderBy(nation => nation.Name).ToList());

            return View("New", viewModel);
        }

        /// <summary>
        /// Convert passed communities to a list of CheckableListTableViewModel
        /// </summary>
        /// <param name="communities">The communities to convert</param>
        /// <returns>List of CheckableListTableViewModel for use in views</returns>
        private List<CheckableListTableViewModel> CommunitiesToCheckableList(List<Community> communities)
        {
            var checkableList = new List<CheckableListTableViewModel>();

            foreach (var community in communities)
            {
                checkableList.Add(new CheckableListTableViewModel()
                {
                    Id = community.Id,
                    Label = community.Name,
                    Checked = false
                });
            }

            return checkableList;
        }

        /// <summary>
        /// Convert passed nations to a list of LinkedCheckableListTableViewModel
        /// </summary>
        /// <param name="nations">The nations to convert</param>
        /// <returns>List of LinkedCheckableListTableViewModel for use in views</returns>
        private List<LinkedCheckableListTableViewModel> NationsToCheckableList(List<Nation> nations)
        {
            var checkableList = new List<LinkedCheckableListTableViewModel>();

            foreach (var nation in nations)
            {
                checkableList.Add(new LinkedCheckableListTableViewModel()
                {
                    Id = nation.Id,
                    LinkedId = nation.CommunityId,
                    Label = nation.Name,
                    Checked = false
                });
            }

            return checkableList;
        }

        /// <summary>
        /// Create a new Releasability using POST data
        /// </summary>
        /// <param name="model">Model the form will bind to</param>
        /// <returns>The same form if model is invalid or redirect to index</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult New([Bind(Exclude = "Id")]ReleasabilityViewModel model)
        {
            ActionResult returnResult = View(model);

            if (ModelState.IsValid)
            {
                var releasability = ConvertToEntity(model);

                try
                {
                    m_releasabilityRepository.Save(releasability);
                    returnResult = RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return returnResult;
        }

        /// <summary>
        /// Returns a view for updating a Releasability matching the supplied Id
        /// </summary>
        /// <param name="id">Id of entity</param>
        /// <returns>View containing edit form</returns>
        public ActionResult Update(int id)
        {
            var view = default(ActionResult);

            try
            {
                var releasability = m_releasabilityRepository.Get(id);

                var model = new ReleasabilityViewModel()
                {
                    Id = releasability.Id,
                    Name = releasability.Name,
                    CommunitiesList = CommunitiesToCheckableList(m_communityRepository.Get().OrderBy(community => community.Name).ToList()),
                    NationsList = NationsToCheckableList(m_nationRepository.Get().OrderBy(nation => nation.Name).ToList())
                };

                foreach (var community in releasability.Communities)
                {
                    model.CommunitiesList
                        .Where(listItem => listItem.Id == community.Id)
                        .First().Checked = true;
                }

                foreach (var nation in releasability.Nations)
                {
                    model.NationsList
                        .Where(listItem => listItem.Id == nation.Id)
                        .First().Checked = true;
                }

                view = View("Update", model);
            }
            catch (EntityNotFoundException)
            {
                view = new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return view;
        }

        /// <summary>
        /// Updates the Releasability within the database
        /// </summary>
        /// <param name="model">View model the form will bind to</param>
        /// <returns>Redirect to index on success, view with errors otherwise</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(ReleasabilityViewModel model)
        {
            ActionResult returnView = View(model);

            if (ModelState.IsValid)
            {
                try
                {
                    var releasability = m_releasabilityRepository.Get(model.Id);

                    //Remove current saved communities and nations
                    foreach (var community in releasability.Communities.ToList())
                    {
                        releasability.Communities.Remove(community);
                    }

                    foreach (var nation in releasability.Nations.ToList())
                    {
                        releasability.Nations.Remove(nation);
                    }

                    //Set new name & communites and nations
                    releasability.Name = model.Name;

                    foreach (var community in model.CommunitiesList)
                    {
                        if (community.Checked)
                        {
                            var communityObject = m_communityRepository.Get(community.Id);
                            releasability.Communities.Add(communityObject);
                        }
                    }

                    foreach (var nation in model.NationsList)
                    {
                        if (nation.Checked)
                        {
                            var nationObject = m_nationRepository.Get(nation.Id);
                            releasability.Nations.Add(nationObject);
                        }
                    }

                    m_releasabilityRepository.Save(releasability);

                    returnView = RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            return returnView;
        }

        /// <summary>
        /// Converts a ReleasabilityViewModel to a Releasability entity
        /// </summary>
        /// <param name="model">CommunityViewModel to convert</param>
        /// <returns>Community entity</returns>
        private Releasability ConvertToEntity(ReleasabilityViewModel model)
        {
            var releasability = new Releasability(model.Name, model.Id)
            {
                Communities = new List<Community>(),
                Nations = new List<Nation>()
            };

            foreach (var community in model.CommunitiesList)
            {
                if (community.Checked)
                {
                    var communityObject = m_communityRepository.Get(community.Id);
                    releasability.Communities.Add(communityObject);
                }
            }

            foreach (var nation in model.NationsList)
            {
                if (nation.Checked)
                {
                    var nationObject = m_nationRepository.Get(nation.Id);
                    releasability.Nations.Add(nationObject);
                }
            }

            return releasability;
        }
    }
}
