using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models.Documents;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Ac322;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.ChangeProposals;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.GeneralDocuments;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Imsm;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Imstam;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Imswm;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Mcm;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Nhqc3s;
using Nato.Cms.App.Web.Models.Documents.UpdateDocumentDetailsViewModels.Papers;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.DocumentMetadataUpdateService;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.PermissionService.Documents;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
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
        /// Service factory for getting the permission service for a given document.
        /// </summary>
        private readonly DocumentPermissionServiceFactory _documentPermissionServiceFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentUpdateController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of work for interaction with the database.</param>
        /// <param name="permissionChecker">Permission checker to inject into the permission service.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        /// <param name="releasabilityService">Service for interaction with <see cref="Releasability"/> entities.</param>
        /// <param name="imsDocumentService">Service for interaction with <see cref="ImsDocument"/> entities.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder to create <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder to create a <see cref="ClassificationEditorModel"/>.</param>
        public DocumentUpdateController(
            ILogger logger,
            UnitOfWork unitOfWork,
            IPermissionChecker permissionChecker,
            IDocumentRevisionService documentRevisionService,
            IClassificationService classificationService,
            IReleasabilityService releasabilityService,
            IImsDocumentService imsDocumentService,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
            : base(logger, unitOfWork)
        {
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
            _documentPermissionServiceFactory = new DocumentPermissionServiceFactory(UnitOfWork, PermissionChecker, documentRevisionService);

        }

        /// <summary>
        /// Retrieve the modal for updating a <see cref="Revision"/>'s details.
        /// </summary>
        /// <param name="id">Id of the document to update details for.</param>
        /// <returns>Partial view with modal body containing <see cref="Revision"/> details to update.</returns>
        [HttpGet]
        public PartialViewResult UpdateDocumentDetailsModal(int id)
        {
            var returnResult = default(PartialViewResult);
            var document = UnitOfWork.GetRepository<Document>().Get(id);

            if (CanEditMetdata(document))
            {
                var viewDtoFactory = new UpdateDocumentPartialViewFactory(UnitOfWork, GetCurrentUser(), _classificationService, _releasabilityEditorModelBuilder, _classificationEditorModelBuilder);
                var viewDto = viewDtoFactory.GetViewForDocument(document);
                returnResult = PartialView(viewDto.ViewName, viewDto.Model);
            }
            else
            {
                throw new MissingPermissionException("You do not have permission to edit the metadata of this document.");
            }

            return returnResult;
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
            var viewModelBuilder = new UpdateChangeProposalDetailsViewModelBuilder(UnitOfWork, GetCurrentUser(), _releasabilityEditorModelBuilder, _classificationEditorModelBuilder);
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
        /// Method for updating the metadata of an <see cref="Ac322Document"/>.
        /// </summary>
        /// <param name="viewModel">The view model to update the document with.</param>
        /// <returns>Default action result.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireIsNatoSupportStaff]
        public PartialViewResult UpdateAc322Details(UpdateAc322DetailsViewModel viewModel)
        {
            var model = viewModel;
            var viewModelBuilder = new UpdateAc322DetailsViewModelBuilder(UnitOfWork, GetCurrentUser(), _classificationEditorModelBuilder, _releasabilityEditorModelBuilder);
            var ac322ToUpdate = UnitOfWork.GetRepository<Ac322Document>().Get(model.DocumentId);
            var result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(ac322ToUpdate), model);
            Response.StatusCode = 400;

            try
            {
                if (ModelState.IsValid)
                {
                    var ac322UpdateService = new Ac322MetadataUpdateService(UnitOfWork, _documentRevisionService, PermissionChecker);
                    var newAc322 = new UpdateAc322DetailsDomainModelBuilder(UnitOfWork, _classificationService, _releasabilityService, _imsDocumentService)
                        .WithViewModel(model)
                        .Build();

                    ac322UpdateService.UpdateMetadata(newAc322, GetCurrentUser());
                    result = default(PartialViewResult);
                    Response.StatusCode = 200;
                }
                else
                {
                    model = viewModelBuilder.WithViewModel(viewModel).Build();
                    result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(ac322ToUpdate), model);
                }
            }
            catch (ModelInvalidException exception)
            {
                model = viewModelBuilder.WithViewModel(viewModel).Build();
                result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(ac322ToUpdate), model);
                ModelState.AddModelErrors(exception.ModelErrors);
            }

            return result;
        }

        /// <summary>
        /// Method for updating the metadata of an <see cref="Nhqc3sDocument"/>.
        /// </summary>
        /// <param name="viewModel">The view model to update the document with.</param>
        /// <returns>Default action result.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireIsNatoSupportStaff]
        public PartialViewResult UpdateNhqc3sDetails(UpdateNhqc3sDetailsViewModel viewModel)
        {
            var model = viewModel;
            var viewModelBuilder = new UpdateNhqc3sDetailsViewModelBuilder(UnitOfWork, GetCurrentUser(), _classificationEditorModelBuilder, _releasabilityEditorModelBuilder);
            var nhqc3sToUpdate = UnitOfWork.GetRepository<Nhqc3sDocument>().Get(model.DocumentId);
            var result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(nhqc3sToUpdate), model);
            Response.StatusCode = 400;

            try
            {
                if (ModelState.IsValid)
                {
                    var nhqc3sUpdateService = new Nhqc3sMetadataUpdateService(UnitOfWork, _documentRevisionService, PermissionChecker);
                    var newNhqc3s = new UpdateNhqc3sDetailsDomainModelBuilder(UnitOfWork, _classificationService, _releasabilityService, _imsDocumentService)
                        .WithViewModel(model)
                        .Build();
                    nhqc3sUpdateService.UpdateMetadata(newNhqc3s, GetCurrentUser());
                    result = default(PartialViewResult);
                    Response.StatusCode = 200;
                }
                else
                {
                    model = viewModelBuilder.WithViewModel(viewModel).Build();
                    result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(nhqc3sToUpdate), model);
                }
            }
            catch (ModelInvalidException exception)
            {
                model = viewModelBuilder.WithViewModel(viewModel).Build();
                result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(nhqc3sToUpdate), model);
                ModelState.AddModelErrors(exception.ModelErrors);
            }

            return result;
        }

        /// <summary>
        /// Method for updating the metadata of an <see cref="ImstamDocument"/>.
        /// </summary>
        /// <param name="viewModel">The view model to update the document with.</param>
        /// <returns>Default action result.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireIsNatoSupportStaff]
        public PartialViewResult UpdateImstamDetails(UpdateImstamDetailsViewModel viewModel)
        {
            var model = viewModel;
            var viewModelBuilder = new UpdateImstamDetailsViewModelBuilder(UnitOfWork, GetCurrentUser(), _classificationEditorModelBuilder, _releasabilityEditorModelBuilder);
            var imstamToUpdate = UnitOfWork.GetRepository<ImstamDocument>().Get(model.DocumentId);
            var result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(imstamToUpdate), model);
            Response.StatusCode = 400;

            try
            {
                if (ModelState.IsValid)
                {
                    var imstamUpdateService = new ImstamMetadataUpdateService(UnitOfWork, _documentRevisionService, PermissionChecker);
                    var newImstam = new UpdateImstamDetailsDomainModelBuilder(UnitOfWork, _classificationService, _releasabilityService, _imsDocumentService)
                        .WithViewModel(model)
                        .Build();
                    imstamUpdateService.UpdateMetadata(newImstam, GetCurrentUser());
                    result = default(PartialViewResult);
                    Response.StatusCode = 200;
                }
                else
                {
                    model = viewModelBuilder.WithViewModel(viewModel).Build();
                    result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(imstamToUpdate), model);
                }
            }
            catch (ModelInvalidException exception)
            {
                model = viewModelBuilder.WithViewModel(viewModel).Build();
                result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(imstamToUpdate), model);
                ModelState.AddModelErrors(exception.ModelErrors);
            }

            return result;
        }

        /// <summary>
        /// Method for updating the metadata of an <see cref="ImswmDocument"/>.
        /// </summary>
        /// <param name="viewModel">The view model to update the document with.</param>
        /// <returns>Default action result.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireIsNatoSupportStaff]
        public PartialViewResult UpdateImswmDetails(UpdateImswmDetailsViewModel viewModel)
        {
            var model = viewModel;
            var viewModelBuilder = new UpdateImswmDetailsViewModelBuilder(UnitOfWork, GetCurrentUser(), _classificationEditorModelBuilder, _releasabilityEditorModelBuilder);
            var imswmToUpdate = UnitOfWork.GetRepository<ImswmDocument>().Get(model.DocumentId);
            var result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(imswmToUpdate), model);
            Response.StatusCode = 400;

            try
            {
                if (ModelState.IsValid)
                {
                    var imswmUpdateService = new ImswmMetadataUpdateService(UnitOfWork, _documentRevisionService, PermissionChecker);
                    var newImswm = new UpdateImswmDetailsDomainModelBuilder(UnitOfWork, _classificationService, _releasabilityService, _imsDocumentService)
                        .WithViewModel(model)
                        .Build();
                    imswmUpdateService.UpdateMetadata(newImswm, GetCurrentUser());
                    result = default(PartialViewResult);
                    Response.StatusCode = 200;
                }
                else
                {
                    model = viewModelBuilder.WithViewModel(viewModel).Build();
                    result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(imswmToUpdate), model);
                }
            }
            catch (ModelInvalidException exception)
            {
                model = viewModelBuilder.WithViewModel(viewModel).Build();
                result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(imswmToUpdate), model);
                ModelState.AddModelErrors(exception.ModelErrors);
            }

            return result;
        }

        /// <summary>
        /// Method for updating the metadata of an <see cref="ImsmDocument"/>.
        /// </summary>
        /// <param name="viewModel">The view model to update the document with.</param>
        /// <returns>Default action result.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireIsNatoSupportStaff]
        public PartialViewResult UpdateImsmDetails(UpdateImsmDetailsViewModel viewModel)
        {
            var model = viewModel;
            var viewModelBuilder = new UpdateImsmDetailsViewModelBuilder(UnitOfWork, GetCurrentUser(), _classificationEditorModelBuilder, _releasabilityEditorModelBuilder);
            var imsmToUpdate = UnitOfWork.GetRepository<ImsmDocument>().Get(model.DocumentId);
            var result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(imsmToUpdate), model);
            Response.StatusCode = 400;

            try
            {
                if (ModelState.IsValid)
                {
                    var imsmUpdateService = new ImsmMetadataUpdateService(UnitOfWork, _documentRevisionService, PermissionChecker);
                    var newImsm = new UpdateImsmDetailsDomainModelBuilder(UnitOfWork, _classificationService, _releasabilityService, _imsDocumentService)
                        .WithViewModel(model)
                        .Build();
                    imsmUpdateService.UpdateMetadata(newImsm, GetCurrentUser());
                    result = default(PartialViewResult);
                    Response.StatusCode = 200;
                }
                else
                {
                    model = viewModelBuilder.WithViewModel(viewModel).Build();
                    result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(imsmToUpdate), model);
                }
            }
            catch (ModelInvalidException exception)
            {
                model = viewModelBuilder.WithViewModel(viewModel).Build();
                result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(imsmToUpdate), model);
                ModelState.AddModelErrors(exception.ModelErrors);
            }

            return result;
        }

        /// <summary>
        /// Method for updating the metadata of an <see cref="McmDocument"/>.
        /// </summary>
        /// <param name="viewModel">The view model to update the document with.</param>
        /// <returns>Default action result.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireIsNatoSupportStaff]
        public PartialViewResult UpdateMcmDetails(UpdateMcmDetailsViewModel viewModel)
        {
            var model = viewModel;
            var viewModelBuilder = new UpdateMcmDetailsViewModelBuilder(UnitOfWork, GetCurrentUser(), _classificationEditorModelBuilder, _releasabilityEditorModelBuilder);
            var mcmToUpdate = UnitOfWork.GetRepository<McmDocument>().Get(model.DocumentId);
            var result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(mcmToUpdate), model);
            Response.StatusCode = 400;

            try
            {
                if (ModelState.IsValid)
                {
                    var mcmUpdateService = new McmMetadataUpdateService(UnitOfWork, _documentRevisionService, PermissionChecker);
                    var newMcm = new UpdateMcmDetailsDomainModelBuilder(UnitOfWork, _classificationService, _releasabilityService, _imsDocumentService)
                        .WithViewModel(model)
                        .Build();
                    mcmUpdateService.UpdateMetadata(newMcm, GetCurrentUser());
                    result = default(PartialViewResult);
                    Response.StatusCode = 200;
                }
                else
                {
                    model = viewModelBuilder.WithViewModel(viewModel).Build();
                    result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(mcmToUpdate), model);
                }
            }
            catch (ModelInvalidException exception)
            {
                model = viewModelBuilder.WithViewModel(viewModel).Build();
                result = PartialView(UpdateDocumentPartialViewFactory.GetViewNameForDocument(mcmToUpdate), model);
                ModelState.AddModelErrors(exception.ModelErrors);
            }

            return result;
        }

        /// <summary>
        /// Method for checking to see if the current user has the permission to edit the metadata of the given document.
        /// </summary>
        /// <param name="document">The document to check.</param>
        /// <returns>True if the user has the permission to edit the documents metadata.</returns>
        private bool CanEditMetdata(Document document)
        {
            var permissionService = _documentPermissionServiceFactory.GetServiceForDocument(document, GetCurrentUser());

            return permissionService.CanEditMetadata(document);
        }
    }
}