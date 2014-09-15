using Nato.Cms.App.Web.Models;
using Nato.Cms.Data.Repositories;
using Nato.Cms.Models.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Nato.Cms.App.Web.Controllers
{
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

        private Releasability ConvertToEntity(ReleasabilityViewModel model)
        {
            var releasability = new Releasability(model.Name, model.Id) {
                Communities = new List<Community>(),
                Nations = new List<Nation>()
            };

            releasability.Communities.Add(m_communityRepository.Get(1));

            //foreach (var community in model.CommunitiesList)
            //{
            //    if (community.Checked)
            //    {
            //        var communityObject = m_communityRepository.Get(community.Id);
            //        releasability.Communities.Add(communityObject);
            //    }
            //}

            //foreach (var nation in model.NationsList)
            //{
            //    if (nation.Checked)
            //    {
            //        var nationObject = m_nationRepository.Get(nation.Id);
            //        releasability.Nations.Add(nationObject);
            //    }
            //}

            return releasability;
        }

        //
        // GET: /Releasability/Update/5
        public ActionResult Update(int id)
        {
            return View();
        }

        //
        // POST: /Releasability/Update/5
        [HttpPost]
        public ActionResult Update(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
