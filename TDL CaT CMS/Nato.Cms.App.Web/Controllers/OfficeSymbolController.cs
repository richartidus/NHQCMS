using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models.OfficeSymbols;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for actions related to <see cref="OfficeSymbol"/>.
    /// </summary>
    [RequireSuperUserOrIsNatoSupportStaff]
    public class OfficeSymbolController : CmsController
    {
        /// <summary>
        /// Service to work with <see cref="OfficeSymbol"/> objects.
        /// </summary>
        private readonly OfficeSymbolService _officeSymbolService;

        /// <summary>
        /// Initializes a new instance of the <see cref="OfficeSymbolController"/> class.
        /// </summary>
        /// <param name="logger">Service to write log messages with.</param>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        public OfficeSymbolController(
            ILogger logger,
            UnitOfWork unitOfWork)
            : base(logger, unitOfWork)
        {
            _officeSymbolService = new OfficeSymbolService(UnitOfWork);
        }

        /// <summary>
        /// Gets a list of all available <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <returns>View containing table of results.</returns>
        [HttpGet]
        public ActionResult Index()
        {
            var symbols = _officeSymbolService.GetAll()
                .ToList()
                .Select(symbol => new OfficeSymbolItemViewModel(symbol));

            var viewModel = new OfficeSymbolViewModel(symbols)
            {
                IsSuperUser = GetCurrentUser().SuperUser
            };

            return View(viewModel);
        }

        /// <summary>
        /// Gets the view to create a new <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <returns>Form to create a new symbol.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult New()
        {
            var viewModel = new NewOfficeSymbolViewModelBuilder(UnitOfWork)
                .SetViewModel(new NewOfficeSymbolViewModel())
                .Build();

            return View(viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <param name="viewModel">Details to create the new symbol from.</param>
        /// <returns>Redirect to index on success, view with errors on failure.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult New(NewOfficeSymbolViewModel viewModel)
        {
            ActionResult result = View(new NewOfficeSymbolViewModelBuilder(UnitOfWork)
                .SetViewModel(viewModel)
                .Build());

            if (ModelState.IsValid)
            {
                try
                {
                    var domainModel = new NewOfficeSymbolDomainModelBuilder(UnitOfWork)
                        .SetViewModel(viewModel)
                        .Build();
                    _officeSymbolService.Save(domainModel);
                    result = RedirectToAction("Index");
                }
                catch (ModelInvalidException modelInvalidException)
                {
                    ModelState.AddModelErrors(modelInvalidException.ModelErrors);
                }
            }

            return result;
        }

        /// <summary>
        /// Gets the view to update an <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <param name="id">Database ID of the office symbol to update.</param>
        /// <returns>Form to update the symbol.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Update(int id)
        {
            var officeSymbol = _officeSymbolService.Get(id);
            var updateViewModel = new UpdateOfficeSymbolViewModelBuilder(UnitOfWork)
                .SetDomainModel(officeSymbol)
                .Build();

            return View(updateViewModel);
        }

        /// <summary>
        /// Processes a request to update an <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <param name="viewModel">Details to update the symbol with.</param>
        /// <returns>Redirect to index on success, view with errors on failure.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Update(UpdateOfficeSymbolViewModel viewModel)
        {
            ActionResult result = View(new UpdateOfficeSymbolViewModelBuilder(UnitOfWork)
                .SetViewModel(viewModel)
                .Build());

            if (ModelState.IsValid)
            {
                try
                {
                    var domainModel = new UpdateOfficeSymbolDomainModelBuilder(UnitOfWork)
                        .SetViewModel(viewModel)
                        .Build();
                    _officeSymbolService.Save(domainModel);
                    result = RedirectToAction("Index");
                }
                catch (ModelInvalidException modelInvalidException)
                {
                    ModelState.AddModelErrors(modelInvalidException.ModelErrors);
                }
            }

            return result;
        }

        /// <summary>
        /// Archives an existing <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <param name="id"><see cref="DataStoreEntityBase.Id"/> of the symbol to archive.</param>
        /// <returns>Confirmation view to archive symbol.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archive(int id)
        {
            var unarchivedSymbol = _officeSymbolService.Get(id);
            return View(new ArchiveOfficeSymbolViewModel(unarchivedSymbol));
        }

        /// <summary>
        /// Processes a request to archive a <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <param name="model">Details of the symbol to archive.</param>
        /// <returns>Redirect to Index on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Archive(ArchiveOfficeSymbolViewModel model)
        {
            var officeSymbol = _officeSymbolService.Get(model.Id);
            _officeSymbolService.Archive(officeSymbol);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Gets a list of all archived <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <returns>View containing table of results.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Archived()
        {
            var archivedSymbols = _officeSymbolService
                .GetAllArchived()
                .Select(archivedSymbol => new OfficeSymbolItemViewModel(archivedSymbol));

            return View(archivedSymbols);
        }

        /// <summary>
        /// Reinstate an existing <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <param name="id"><see cref="DataStoreEntityBase.Id"/> of the symbol to reinstate.</param>
        /// <returns>Confirmation view to reinstate symbol.</returns>
        [HttpGet]
        [RequireSuperUser]
        public ActionResult Reinstate(int id)
        {
            var archivedSymbol = _officeSymbolService.Get(id, true);
            return View(new ArchiveOfficeSymbolViewModel(archivedSymbol));
        }

        /// <summary>
        /// Processes a request to reinstate a <see cref="OfficeSymbol"/>.
        /// </summary>
        /// <param name="model">Details of the symbol to reinstate.</param>
        /// <returns>Redirect to <see cref="Archived"/> on success.</returns>
        [HttpPost]
        [RequireSuperUser]
        [ValidateAntiForgeryToken]
        public ActionResult Reinstate(ArchiveOfficeSymbolViewModel model)
        {
            var officeSymbol = _officeSymbolService.Get(model.Id, true);
            _officeSymbolService.Archive(officeSymbol, false);

            return RedirectToAction("Archived");
        }
    }
}
