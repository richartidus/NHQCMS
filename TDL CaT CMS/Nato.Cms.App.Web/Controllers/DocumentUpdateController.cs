using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Documents;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.ChangeProposals;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.GeneralDocuments;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Papers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.DocumentMetadataUpdateService;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for updating <see cref="Document"/> entities.
    /// </summary>
    public class DocumentUpdateController : CmsController
    {
        /// <summary>
        /// Document revision service.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Helper for handling the selecting of a <see cref="Releasability"/>.
        /// </summary>
        private readonly ReleasabilityMembersHelper _releasabilityMembersHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentUpdateController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        public DocumentUpdateController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IDocumentRevisionService documentRevisionService)
            : base(logger, unitOfWork)
        {
            _documentRevisionService = documentRevisionService;
            _releasabilityMembersHelper = new ReleasabilityMembersHelper(unitOfWork);
        }

        /// <summary>
        /// Retrieve the modal for updating a <see cref="Revision"/>'s details.
        /// </summary>
        /// <param name="id">Id of the revision to update details for.</param>
        /// <returns>Partial view with modal body containing <see cref="Revision"/> details to update.</returns>
        [HttpGet]
        [RequireInGroup("id", ResolverIdSource.RevisionId)]
        public PartialViewResult UpdateDocumentDetailsModal(int id)
        {
            var viewDtoFactory = new UpdateDocumentPartialViewFactory(UnitOfWork, GetCurrentUser());
            var document = UnitOfWork.GetRepository<Document>().Get(id);
            var viewDto = viewDtoFactory.GetViewForDocument(document);

            return PartialView(viewDto.ViewName, viewDto.Model);
        }

        /// <summary>
        /// Processes a request to update a <see cref="Paper"/>'s details.
        /// </summary>
        /// <param name="model">View model containing post data for the request.</param>
        /// <returns>View containing the success of the operation.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult UpdatePaperDetails(UpdatePaperDetailsViewModel model)
        {
            var viewModel = model;
            var viewModelBuilder = new UpdatePaperDetailsViewModelBuilder(UnitOfWork, GetCurrentUser());
            var paperToUpdate = UnitOfWork.GetRepository<Paper>().Get(viewModel.DocumentId);
            var result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(paperToUpdate), viewModel);
            Response.StatusCode = 400;

            try
            {
                if (ModelState.IsValid)
                {
                    var paperUpdateService = new PaperMetadataUpdateService(UnitOfWork, _documentRevisionService, PermissionChecker);
                    var newPaper = new UpdatePaperDomainModelBuilder(UnitOfWork, _releasabilityMembersHelper)
                        .WithViewModel(viewModel)
                        .Build();

                    paperUpdateService.UpdateMetadata(newPaper, GetCurrentUser());
                    result = default(PartialViewResult);
                    Response.StatusCode = 200;
                }
                else
                {
                    viewModel = viewModelBuilder.WithPaper(paperToUpdate).WithViewModel(viewModel).Build();
                }
            }
            catch (ModelInvalidException exception)
            {
                viewModel = viewModelBuilder.WithPaper(paperToUpdate).WithViewModel(viewModel).Build();
                ModelState.AddModelErrors(exception.ModelErrors);
                result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(paperToUpdate), viewModel);
            }

            return result;
        }

        /// <summary>
        /// Processes a request to update a <see cref="GeneralDocument"/>'s details.
        /// </summary>
        /// <param name="model">View model containing post data for the request.</param>
        /// <returns>View containing the success of the operation.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult UpdateGeneralDocumentDetails(UpdateGeneralDocumentDetailsViewModel model)
        {
            var viewModel = model;
            var viewModelBuilder = new UpdateGeneralDocumentDetailsViewModelBuilder(UnitOfWork, GetCurrentUser());
            var generalDocumentToUpdate = UnitOfWork.GetRepository<GeneralDocument>().Get(viewModel.DocumentId);
            var result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(generalDocumentToUpdate), viewModel);
            Response.StatusCode = 400;

            try
            {
                if (ModelState.IsValid)
                {
                    var generalDocumentUpdateService = new GeneralDocumentMetadataUpdateService(UnitOfWork, _documentRevisionService, PermissionChecker);
                    var newGeneralDocument = new UpdateGeneralDocumentDomainModelBuilder(UnitOfWork, _releasabilityMembersHelper)
                        .WithViewModel(viewModel)
                        .Build();

                    generalDocumentUpdateService.UpdateMetadata(newGeneralDocument, GetCurrentUser());
                    result = default(PartialViewResult);
                    Response.StatusCode = 200;
                }
                else
                {
                    viewModel = viewModelBuilder.WithGeneralDocument(generalDocumentToUpdate).WithViewModel(viewModel).Build();
                }
            }
            catch (ModelInvalidException exception)
            {
                viewModel = viewModelBuilder.WithGeneralDocument(generalDocumentToUpdate).WithViewModel(viewModel).Build();
                ModelState.AddModelErrors(exception.ModelErrors);
                result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(generalDocumentToUpdate), viewModel);
            }

            return result;
        }

        /// <summary>
        /// Processes a request to update a document's details.
        /// </summary>
        /// <param name="viewModel">View model containing post data for the request.</param>
        /// <returns>View containing the success of the operation.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult UpdateChangeProposalDetails(UpdateChangeProposalDetailsViewModel model)
        {
            var viewModel = model;
            var viewModelBuilder = new UpdateChangeProposalDetailsViewModelBuilder(UnitOfWork, GetCurrentUser());
            var changeProposalToUpdate = UnitOfWork.GetRepository<ChangeProposal>().Get(viewModel.DocumentId);
            var result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(changeProposalToUpdate), viewModel);
            Response.StatusCode = 400;

            try
            {
                if (ModelState.IsValid)
                {
                    var changeProposalUpdateService = new ChangeProposalMetadataUpdateService(UnitOfWork, _documentRevisionService, PermissionChecker);
                    var newChangeProposal = new UpdateChangeProposalDomainModelBuilder(UnitOfWork, _releasabilityMembersHelper)
                        .WithViewModel(viewModel)
                        .Build();
                    changeProposalUpdateService.UpdateMetadata(newChangeProposal, GetCurrentUser());
                    result = default(PartialViewResult);
                    Response.StatusCode = 200;
                }
                else
                {
                    viewModel = viewModelBuilder.WithChangeProposal(changeProposalToUpdate).WithViewModel(viewModel).Build();
                }
            }
            catch (ModelInvalidException exception)
            {
                viewModel = viewModelBuilder.WithChangeProposal(changeProposalToUpdate).WithViewModel(viewModel).Build();
                ModelState.AddModelErrors(exception.ModelErrors);
                result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(changeProposalToUpdate), viewModel);
            }

            return result;
        }
    }
}