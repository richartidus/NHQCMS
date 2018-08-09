using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Builders.Ac322;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Ac322;
using Nato.Cms.App.Web.Models.Documents;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.ChangeProposals;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.GeneralDocuments;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Papers;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.NatoWorkingStructures;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.DocumentMetadataUpdateService;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for updating <see cref="Document"/> entities.
    /// </summary>
    public class DocumentUpdateController : CmsController
    {
        /// <summary>
        /// The pipeline to the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Document revision service.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Builder to create <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        private readonly ReleasabilityEditorModelBuilder _releasabilityEditorModelBuilder;

        /// <summary>
        /// Helper for handling the selecting of a <see cref="Releasability"/>.
        /// </summary>
        private readonly ReleasabilityMembersHelper _releasabilityMembersHelper;

        /// <summary>
        /// Builder for building a <see cref="ClassificationEditorModel"/>.
        /// </summary>
        private readonly ClassificationEditorModelBuilder _classificationEditorModelBuilder;

        /// <summary>
        /// Service for interaction with <see cref="Classification"/> entities.
        /// </summary>
        private readonly IClassificationService _classificationService;

        /// <summary>
        /// Service for interaction with <see cref="Releasability"/> entities.
        /// </summary>
        private readonly IReleasabilityService _releasabilityService;

        /// <summary>
        /// Service for interaction with <see cref="ImsDocument"/> entities.
        /// </summary>
        private readonly IImsDocumentService _imsDocumentService;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentUpdateController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        /// <param name="releasabilityService">Service for interaction with <see cref="Releasability"/> entities.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder to create <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder to create a <see cref="ClassificationEditorModel"/>.</param>
        public DocumentUpdateController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IDocumentRevisionService documentRevisionService,
            IClassificationService classificationService,
            IReleasabilityService releasabilityService,
            IImsDocumentService imsDocumentService,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
            : base(logger, unitOfWork)
        {
            _unitOfWork = unitOfWork
                ?? throw new ArgumentNullException(nameof(unitOfWork), "Cannot be null.");
            _documentRevisionService = documentRevisionService
                ?? throw new ArgumentNullException(nameof(documentRevisionService), "Cannot be null.");
            _classificationService = classificationService
                ?? throw new ArgumentNullException(nameof(classificationService), "Cannot be null.");
            _releasabilityService = releasabilityService
                ?? throw new ArgumentNullException(nameof(releasabilityService), "Cannot be null.");
            _imsDocumentService = imsDocumentService
                ?? throw new ArgumentNullException(nameof(imsDocumentService), "Cannot be null.");
            _releasabilityEditorModelBuilder = releasabilityEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(releasabilityEditorModelBuilder), "Cannot be null.");
            _releasabilityMembersHelper = new ReleasabilityMembersHelper(unitOfWork);
            _classificationEditorModelBuilder = classificationEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(classificationEditorModelBuilder), "Cannot be null.");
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
            var viewDtoFactory = new UpdateDocumentPartialViewFactory(UnitOfWork, GetCurrentUser(), _classificationService, _releasabilityEditorModelBuilder, _classificationEditorModelBuilder);
            var document = UnitOfWork.GetRepository<Document>().Get(id);
            var viewDto = viewDtoFactory.GetViewForDocument(document);

            return PartialView(viewDto.ViewName, viewDto.Model);
        }

        /// <summary>
        /// Processes a request to update a <see cref="Paper"/>'s details.
        /// </summary>
        /// <param name="viewModel">View model containing post data for the request.</param>
        /// <returns>View containing the success of the operation.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult UpdatePaperDetails(UpdatePaperDetailsViewModel viewModel)
        {
            var model = viewModel;
            var viewModelBuilder = new UpdatePaperDetailsViewModelBuilder(UnitOfWork, GetCurrentUser(), _classificationService, _releasabilityEditorModelBuilder, _classificationEditorModelBuilder);
            var paperToUpdate = UnitOfWork.GetRepository<Paper>().Get(model.DocumentId);
            var result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(paperToUpdate), model);
            Response.StatusCode = 400;

            try
            {
                if (ModelState.IsValid)
                {
                    var paperUpdateService = new PaperMetadataUpdateService(UnitOfWork, _documentRevisionService, PermissionChecker);
                    var newPaper = new UpdatePaperDomainModelBuilder(UnitOfWork, _releasabilityMembersHelper)
                        .WithViewModel(model)
                        .Build();

                    paperUpdateService.UpdateMetadata(newPaper, GetCurrentUser());
                    result = default(PartialViewResult);
                    Response.StatusCode = 200;
                }
                else
                {
                    model = viewModelBuilder.WithPaper(paperToUpdate).WithViewModel(model).Build();
                }
            }
            catch (ModelInvalidException exception)
            {
                model = viewModelBuilder.WithPaper(paperToUpdate).WithViewModel(model).Build();
                ModelState.AddModelErrors(exception.ModelErrors);
            }

            return result;
        }

        /// <summary>
        /// Processes a request to update a <see cref="GeneralDocument"/>'s details.
        /// </summary>
        /// <param name="viewModel">View model containing post data for the request.</param>
        /// <returns>View containing the success of the operation.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult UpdateGeneralDocumentDetails(UpdateGeneralDocumentDetailsViewModel viewModel)
        {
            var model = viewModel;
            var viewModelBuilder = new UpdateGeneralDocumentDetailsViewModelBuilder(UnitOfWork, GetCurrentUser(), _classificationService, _releasabilityEditorModelBuilder, _classificationEditorModelBuilder);
            var generalDocumentToUpdate = UnitOfWork.GetRepository<GeneralDocument>().Get(model.DocumentId);
            var result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(generalDocumentToUpdate), model);
            Response.StatusCode = 400;

            try
            {
                if (ModelState.IsValid)
                {
                    var generalDocumentUpdateService = new GeneralDocumentMetadataUpdateService(UnitOfWork, _documentRevisionService, PermissionChecker);
                    var newGeneralDocument = new UpdateGeneralDocumentDomainModelBuilder(UnitOfWork, _releasabilityMembersHelper)
                        .WithViewModel(model)
                        .Build();

                    generalDocumentUpdateService.UpdateMetadata(newGeneralDocument, GetCurrentUser());
                    result = default(PartialViewResult);
                    Response.StatusCode = 200;
                }
                else
                {
                    model = viewModelBuilder.WithGeneralDocument(generalDocumentToUpdate).WithViewModel(model).Build();
                }
            }
            catch (ModelInvalidException exception)
            {
                model = viewModelBuilder.WithGeneralDocument(generalDocumentToUpdate).WithViewModel(model).Build();
                ModelState.AddModelErrors(exception.ModelErrors);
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
        public PartialViewResult UpdateChangeProposalDetails(UpdateChangeProposalDetailsViewModel viewModel)
        {
            var model = viewModel;
            var viewModelBuilder = new UpdateChangeProposalDetailsViewModelBuilder(UnitOfWork, GetCurrentUser(), _classificationService,  _releasabilityEditorModelBuilder, _classificationEditorModelBuilder);
            var changeProposalToUpdate = UnitOfWork.GetRepository<ChangeProposal>().Get(model.DocumentId);
            var result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(changeProposalToUpdate), model);
            Response.StatusCode = 400;

            try
            {
                if (ModelState.IsValid)
                {
                    var changeProposalUpdateService = new ChangeProposalMetadataUpdateService(UnitOfWork, _documentRevisionService, PermissionChecker);
                    var newChangeProposal = new UpdateChangeProposalDomainModelBuilder(UnitOfWork, _releasabilityMembersHelper, _releasabilityService)
                        .WithViewModel(model)
                        .Build();
                    changeProposalUpdateService.UpdateMetadata(newChangeProposal, GetCurrentUser());
                    result = default(PartialViewResult);
                    Response.StatusCode = 200;
                }
                else
                {
                    model = viewModelBuilder.WithChangeProposal(changeProposalToUpdate).WithViewModel(viewModel).Build();
                }
            }
            catch (ModelInvalidException exception)
            {
                model = viewModelBuilder.WithChangeProposal(changeProposalToUpdate).WithViewModel(viewModel).Build();
                ModelState.AddModelErrors(exception.ModelErrors);
            }

            return result;
        }

        /// <summary>
        /// Method for getting and returning the Update modal to update Ac322 metadata.
        /// </summary>
        /// <param name="id">The Id of the document to update.</param>
        /// <returns>The update modal.</returns>
        [HttpGet]
        public PartialViewResult UpdateAc322MetadataModal(int id)
        {
            var returnResult = default(PartialViewResult);

            var documentToUpdate = UnitOfWork.GetRepository<Ac322Document>()
                .UnderlyingDbSet()
                .Single(document => document.Id == id);

            var updateAc322MetadataViewModel = new UpdateAc322MetadataViewModel(documentToUpdate);

            updateAc322MetadataViewModel.Releasability = _releasabilityEditorModelBuilder
                .SetEditorUser(GetCurrentUser())
                .SetSelectedReleasability(documentToUpdate.Releasability)
                .Build();

            updateAc322MetadataViewModel.Classification = _classificationEditorModelBuilder
                .SetSelectedClassification(documentToUpdate.Classification.Id)
                .Build();

            var actionOfficers = UnitOfWork.GetRepository<User>().Get(user => user.AssociatedBody is SupportStaff)
                .Select(
                    user =>
                        new
                        {
                            Id = user.Id,
                            DisplayName =
                                string.Format(
                                    "{0} {1} {2}, {3}",
                                    user.NatoRankTitle.Name,
                                    user.FirstName,
                                    user.LastName,
                                    user.Nationality.Abbreviation)
                        });

            updateAc322MetadataViewModel.ActionOfficers.AvailableChoices = new SelectList(actionOfficers, "Id", "DisplayName");

            returnResult = PartialView("../Ac322/_UpdateAc322MetadataModal", updateAc322MetadataViewModel);

            return returnResult;
        }

        /// <summary>
        /// Method for updating the metadata of an <see cref="Ac322Document"/>.
        /// </summary>
        /// <param name="viewModel">The view model to update the document with.</param>
        /// <returns>Default action result.</returns>
        [HttpPost]
        public ActionResult UpdateAc322Metadata(UpdateAc322MetadataViewModel viewModel)
        {
            var returnResult = default(ActionResult);

            if (ModelState.IsValid)
            {
                try
                {
                    var builder = new UpdateAc322MetadataDomainModelBuilder(_unitOfWork);
                    var domainModel = builder
                        .SetViewModel(viewModel)
                        .Build();
                    _imsDocumentService.Save(domainModel);
                }
                catch (ModelInvalidException ex)
                {
                    returnResult = RedirectToAction("UpdateAc322MetadataModal", viewModel.Id);
                    ModelState.AddModelErrors(ex.ModelErrors);
                    Response.StatusCode = 400;
                }
            }
            else
            {
                returnResult = RedirectToAction("UpdateAc322MetadataModal", viewModel.Id);
                ModelState.AddModelError("Document", "Unable to update document metadata.");
                Response.StatusCode = 400;
            }

            return returnResult;
        }
    }
}