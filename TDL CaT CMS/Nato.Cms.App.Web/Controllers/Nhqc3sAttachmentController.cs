using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Nhqc3s;
using Nato.Cms.App.Web.Models.Nhqc3s.NewNhqc3sDocumentAttachmentModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Models.Nhqc3sDocumentAttachments;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.DocumentAttachments.Nhqc3s;
using Nato.Cms.Domain.Services.PermissionService.Documents;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for working with <see cref="Nhqc3sDocument"/> entities.
    /// </summary>
    public class Nhqc3sAttachmentController : CmsController
    {
        /// <summary>
        /// Service to use when working with document revisions.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Service to check the permissions between the current user and a document.
        /// </summary>
        private readonly DocumentPermissionServiceFactory _documentPermissionServiceFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="Nhqc3sAttachmentController"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for working with DB data.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        public Nhqc3sAttachmentController(ILogger logger, UnitOfWork unitOfWork, IDocumentRevisionService documentRevisionService)
            : base(logger, unitOfWork)
        {
            _documentRevisionService = documentRevisionService;
            _documentPermissionServiceFactory = new DocumentPermissionServiceFactory(
                unitOfWork,
                PermissionChecker,
                documentRevisionService);
        }

        /// <summary>
        /// Gets the partial panel used to display <see cref="Nhqc3sDocumentReference"/> entities associated with an
        /// <see cref="Nhqc3sDocument"/>.
        /// </summary>
        /// <param name="nhqc3sDocumentId">Data store ID of the <see cref="Nhqc3sDocument"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="Nhqc3sDocumentReference"/> for the <see cref="Nhqc3sDocument"/>.
        /// </returns>
        [HttpGet]
        public PartialViewResult Nhqc3sReferencePanel(int nhqc3sDocumentId)
        {
            var nhqc3sDocument = UnitOfWork.GetRepository<Nhqc3sDocument>().Get(nhqc3sDocumentId);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(nhqc3sDocument, GetCurrentUser());
            var viewModel = new Nhqc3sDocumentAttachmentPartialViewModel(nhqc3sDocument, document => document.References, documentPermissionService.CanEditMetadata(nhqc3sDocument));
            return PartialView("_Nhqc3sReferencePanelPartial", viewModel);
        }

        /// <summary>
        /// Swaps the positions of two <see cref="Nhqc3sDocumentReference"/> entities.
        /// </summary>
        /// <param name="referenceAId">Id of the first <see cref="Nhqc3sDocumentReference"/> to swap.</param>
        /// <param name="referenceBId">Id of the second <see cref="Nhqc3sDocumentReference"/> to swap.</param>
        /// <returns><see cref="Nhqc3sReferencePanel"/> with updated positions.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult SwapNhqc3sReferencePositions(int referenceAId, int referenceBId)
        {
            var nhqc3sDocumentReferenceService = new Nhqc3sDocumentReferenceService(UnitOfWork, _documentRevisionService, GetCurrentUser());

            var referenceA = nhqc3sDocumentReferenceService.Get(referenceAId);
            var referenceB = nhqc3sDocumentReferenceService.Get(referenceBId);

            nhqc3sDocumentReferenceService.SwapPositions(referenceA, referenceB);

            return Nhqc3sReferencePanel(referenceA.Nhqc3sDocument.Id);
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="Nhqc3sDocumentReference"/>.
        /// </summary>
        /// <param name="nhqc3sDocumentId">
        /// ID of the <see cref="Nhqc3sDocument"/> to raise the <see cref="Nhqc3sDocumentReference"/> against.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="Nhqc3sDocumentReference"/>.</returns>
        [HttpGet]
        public PartialViewResult NewNhqc3sReferenceModal(int nhqc3sDocumentId)
        {
            var nhqc3sDocument = UnitOfWork.GetRepository<Nhqc3sDocument>().Get(nhqc3sDocumentId);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(nhqc3sDocument, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(nhqc3sDocument))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + nhqc3sDocument.Id);
            }

            var viewModel = new NewNhqc3sDocumentAttachmentViewModelBuilder(UnitOfWork)
                .SetNhqc3sDocument(nhqc3sDocument)
                .Build();
            return PartialView("_NewNhqc3sReferenceModal", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="Nhqc3sDocumentReference"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to create.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult NewNhqc3sReferenceModal(NewNhqc3sDocumentAttachmentViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                if (ModelState.IsValid == false)
                {
                    throw new ModelInvalidException();
                }

                var newNhqc3sDocumentReference = new NewNhqc3sReferenceDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                var nhqc3sDocumentReferenceService = new Nhqc3sDocumentReferenceService(UnitOfWork, _documentRevisionService, GetCurrentUser());
                nhqc3sDocumentReferenceService.Save(newNhqc3sDocumentReference);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
                var errorViewModel = new NewNhqc3sDocumentAttachmentViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewNhqc3sReferenceModal", errorViewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets a list of <see cref="Revision"/> that can be added as a reference.
        /// </summary>
        /// <param name="query">Filters to use when filtering list of <see cref="Revision"/>s.</param>
        /// <returns>JSON of <see cref="Revision"/>s that can be referenced.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult GetReferenceableRevisions(ReferenceableRevisionQueryModel query)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                var documentReferencing = GetRepository<Nhqc3sDocument>().Get(query.ContainingEntityId.Value);

                try
                {
                    var group = GetRepository<Group>().Get(query.GroupId.Value);
                    var documentType = GetRepository<DocumentType>().Get(query.DocumentTypeId.Value);

                    var nhqc3sDocumentReferenceService = new Nhqc3sDocumentReferenceService(UnitOfWork, _documentRevisionService, GetCurrentUser());
                    result = Json(nhqc3sDocumentReferenceService.GetReferenceableRevisions(documentReferencing, group, documentType)
                        .Select(revision => new ReferenceableRevisionModel(revision))
                        .OrderBy(model => model.DocumentNumberForRevision));
                }
                catch (NoCurrentMeetingException)
                {
                    // If group has no current meeting, just return an empty list since there are no documents that can
                    // be referenced (this can happen and is expected, it is not an error).
                    result = new EmptyResult();
                }
            }
            else
            {
                Response.StatusCode = 400;
                result = Json(ModelState.GetErrors());
            }

            return result;
        }

        /// <summary>
        /// Gets a list of <see cref="Revision"/> that can be added as a reference.
        /// </summary>
        /// <param name="query">Filters to use when filtering list of <see cref="Revision"/>s.</param>
        /// <returns>JSON of <see cref="Revision"/>s that can be referenced.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult GetReferenceableRevisionsAutoCompleteResult(ReferenceableRevisionAutoCompleteQueryModel model)
       {

            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                var documentReferencing = GetRepository<Nhqc3sDocument>().Get(model.ContainingEntityId.Value);

                try
                {
                    var group = GetRepository<Group>().Get(model.GroupId.Value);
                    var documentType = GetRepository<DocumentType>().Get(model.DocumentTypeId.Value);

                    var nhqc3sDocumentReferenceService = new Nhqc3sDocumentReferenceService(UnitOfWork, _documentRevisionService, GetCurrentUser());
                    result = Json(nhqc3sDocumentReferenceService.GetReferenceableRevisionsSearch(documentReferencing, group, documentType, model.Query)
                        .Select(
                            revision => new
                            {
                                id = revision.Id,
                                name = revision.Document.Title
                            })
                        .OrderBy(document => document.name));
                }
                catch (NoCurrentMeetingException)
                {
                    // If group has no current meeting, just return an empty list since there are no documents that can
                    // be referenced (this can happen and is expected, it is not an error).
                    result = new EmptyResult();
                }
            }
            else
            {
                Response.StatusCode = 400;
                result = Json(ModelState.GetErrors());
            }

            return result;
        }

        /// <summary>
        /// Gets the modal contents for deleting an <see cref="Nhqc3sDocumentReference"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="Nhqc3sDocumentReference"/> to delete.</param>
        /// <returns>Modal contents with form to delete an <see cref="Nhqc3sDocumentReference"/>.</returns>
        [HttpGet]
        public PartialViewResult DeleteNhqc3sReferenceModal(int id)
        {
            var nhqc3sDocumentReferenceService = new Nhqc3sDocumentReferenceService(UnitOfWork, _documentRevisionService, GetCurrentUser());
            var nhqc3sDocumentReference = nhqc3sDocumentReferenceService.Get(id);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(nhqc3sDocumentReference.Nhqc3sDocument, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(nhqc3sDocumentReference.Nhqc3sDocument))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + nhqc3sDocumentReference.Nhqc3sDocument.Id);
            }

            var viewModel = new DeleteNhqc3sDocumentAttachmentViewModel(nhqc3sDocumentReference);
            return PartialView("_DeleteNhqc3sReferenceModal", viewModel);
        }

        /// <summary>
        /// Processes a request to delete an <see cref="Nhqc3sDocumentReference"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to delete.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult DeleteNhqc3sReferenceModal(DeleteNhqc3sDocumentAttachmentViewModel viewModel)
        {
            var nhqc3sDocumentReferenceService = new Nhqc3sDocumentReferenceService(UnitOfWork, _documentRevisionService, GetCurrentUser());
            var nhqc3sDocumentReference = nhqc3sDocumentReferenceService.Get(viewModel.Id);

            nhqc3sDocumentReferenceService.Delete(nhqc3sDocumentReference);
            return default(PartialViewResult);
        }

        /// <summary>
        /// Gets the partial panel used to display <see cref="Nhqc3sDocumentAnnex"/> entities associated with an
        /// <see cref="Nhqc3sDocument"/>.
        /// </summary>
        /// <param name="nhqc3sDocumentId">Data store ID of the <see cref="Nhqc3sDocument"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="Nhqc3sDocumentAnnex"/> for the <see cref="Nhqc3sDocument"/>.
        /// </returns>
        [HttpGet]
        public PartialViewResult Nhqc3sAnnexPanel(int nhqc3sDocumentId)
        {
            var nhqc3sDocument = UnitOfWork.GetRepository<Nhqc3sDocument>().Get(nhqc3sDocumentId);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(nhqc3sDocument, GetCurrentUser());
             var viewModel = new Nhqc3sDocumentAttachmentPartialViewModel(nhqc3sDocument, document => document.Annexes, documentPermissionService.CanEditMetadata(nhqc3sDocument));
            return PartialView("_Nhqc3sAnnexPanelPartial", viewModel);
        }

        /// <summary>
        /// Swaps the positions of two <see cref="Nhqc3sDocumentAnnex"/> entities.
        /// </summary>
        /// <param name="annexAId">Id of the first <see cref="Nhqc3sDocumentAnnex"/> to swap.</param>
        /// <param name="annexBId">Id of the second <see cref="Nhqc3sDocumentAnnex"/> to swap.</param>
        /// <returns><see cref="Nhqc3sAnnexPanel"/> with updated positions.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult SwapNhqc3sAnnexPositions(int annexAId, int annexBId)
        {
            var nhqc3sDocumentAnnexService = new Nhqc3sDocumentAnnexService(UnitOfWork, _documentRevisionService, GetCurrentUser());

            var annexA = nhqc3sDocumentAnnexService.Get(annexAId);
            var annexB = nhqc3sDocumentAnnexService.Get(annexBId);

            nhqc3sDocumentAnnexService.SwapPositions(annexA, annexB);

            return Nhqc3sAnnexPanel(annexA.Nhqc3sDocument.Id);
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="Nhqc3sDocumentAnnex"/>.
        /// </summary>
        /// <param name="nhqc3sDocumentId">
        /// ID of the <see cref="Nhqc3sDocument"/> to raise the <see cref="Nhqc3sDocumentAnnex"/> against.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="Nhqc3sDocumentAnnex"/>.</returns>
        [HttpGet]
        public PartialViewResult NewNhqc3sAnnexModal(int nhqc3sDocumentId)
        {
            var nhqc3sDocument = UnitOfWork.GetRepository<Nhqc3sDocument>().Get(nhqc3sDocumentId);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(nhqc3sDocument, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(nhqc3sDocument))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + nhqc3sDocument.Id);
            }

            var viewModel = new NewNhqc3sDocumentAttachmentViewModelBuilder(UnitOfWork)
                .SetNhqc3sDocument(nhqc3sDocument)
                .Build();
            return PartialView("_NewNhqc3sAnnexModal", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="Nhqc3sDocumentAnnex"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to create.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult NewNhqc3sAnnexModal(NewNhqc3sDocumentAttachmentViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                if (ModelState.IsValid == false)
                {
                    throw new ModelInvalidException();
                }

                var nhqc3sDocumentAnnexService = new Nhqc3sDocumentAnnexService(UnitOfWork, _documentRevisionService, GetCurrentUser());

                var newNhqc3sDocumentAnnex = new NewNhqc3sAnnexDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                nhqc3sDocumentAnnexService.Save(newNhqc3sDocumentAnnex);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
                var errorViewModel = new NewNhqc3sDocumentAttachmentViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewNhqc3sAnnexModal", errorViewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets a list of <see cref="Revision"/> that can be added as a annex.
        /// </summary>
        /// <param name="query">Filters to use when filtering list of <see cref="Revision"/>s.</param>
        /// <returns>JSON of <see cref="Revision"/>s that can be annexed.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult GetAnnexableRevisions(ReferenceableRevisionQueryModel query)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                var documentReferencing = GetRepository<Nhqc3sDocument>().Get(query.ContainingEntityId.Value);

                try
                {
                    var group = GetRepository<Group>().Get(query.GroupId.Value);
                    var documentType = GetRepository<DocumentType>().Get(query.DocumentTypeId.Value);

                    var nhqc3sDocumentAnnexService = new Nhqc3sDocumentAnnexService(UnitOfWork, _documentRevisionService, GetCurrentUser());

                    result = Json(nhqc3sDocumentAnnexService.GetAnnexableRevisions(documentReferencing, group, documentType)
                        .Select(revision => new ReferenceableRevisionModel(revision))
                        .OrderBy(model => model.DocumentNumberForRevision));
                }
                catch (NoCurrentMeetingException)
                {
                    // If group has no current meeting, just return an empty list since there are no documents that can
                    // be referenced (this can happen and is expected, it is not an error).
                    result = new EmptyResult();
                }
            }
            else
            {
                Response.StatusCode = 400;
                result = Json(ModelState.GetErrors());
            }

            return result;
        }

        /// <summary>
        /// Gets a list of <see cref="Revision"/> that can be added as a annex.
        /// </summary>
        /// <param name="model">Filters to use when filtering list of <see cref="Revision"/>s.</param>
        /// <returns>JSON of <see cref="Revision"/>s that can be annexed.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult GetAnnexableRevisionsAutoCompleteResult(ReferenceableRevisionAutoCompleteQueryModel model)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                var documentReferencing = GetRepository<Nhqc3sDocument>().Get(model.ContainingEntityId.Value);

                try
                {
                    var group = GetRepository<Group>().Get(model.GroupId.Value);
                    var documentType = GetRepository<DocumentType>().Get(model.DocumentTypeId.Value);

                    var nhqc3sDocumentAnnexService = new Nhqc3sDocumentAnnexService(UnitOfWork, _documentRevisionService, GetCurrentUser());

                    result = Json(nhqc3sDocumentAnnexService.GetAnnexableRevisionsSearch(documentReferencing, group, documentType, model.Query)
                        .Select(
                            revision => new
                            {
                                id = revision.Id,
                                name = revision.Document.Title
                            })
                        .OrderBy(document => document.name));
                }
                catch (NoCurrentMeetingException)
                {
                    // If group has no current meeting, just return an empty list since there are no documents that can
                    // be referenced (this can happen and is expected, it is not an error).
                    result = new EmptyResult();
                }
            }
            else
            {
                Response.StatusCode = 400;
                result = Json(ModelState.GetErrors());
            }

            return result;
        }

        /// <summary>
        /// Gets the modal contents for deleting an <see cref="Nhqc3sDocumentAnnex"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="Nhqc3sDocumentAnnex"/> to delete.</param>
        /// <returns>Modal contents with form to delete an <see cref="Nhqc3sDocumentAnnex"/>.</returns>
        [HttpGet]
        public PartialViewResult DeleteNhqc3sAnnexModal(int id)
        {
            var nhqc3sDocumentAnnexService = new Nhqc3sDocumentAnnexService(UnitOfWork, _documentRevisionService, GetCurrentUser());
            var nhqc3sDocumentAnnex = nhqc3sDocumentAnnexService.Get(id);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(nhqc3sDocumentAnnex.Nhqc3sDocument, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(nhqc3sDocumentAnnex.Nhqc3sDocument))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + nhqc3sDocumentAnnex.Nhqc3sDocument.Id);
            }

            var viewModel = new DeleteNhqc3sDocumentAttachmentViewModel(nhqc3sDocumentAnnex);
            return PartialView("_DeleteNhqc3sAnnexModal", viewModel);
        }

        /// <summary>
        /// Processes a request to delete an <see cref="Nhqc3sDocumentAnnex"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to delete.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult DeleteNhqc3sAnnexModal(DeleteNhqc3sDocumentAttachmentViewModel viewModel)
        {
            var nhqc3sDocumentAnnexService = new Nhqc3sDocumentAnnexService(UnitOfWork, _documentRevisionService, GetCurrentUser());
            var nhqc3sDocumentAnnex = nhqc3sDocumentAnnexService.Get(viewModel.Id);

            nhqc3sDocumentAnnexService.Delete(nhqc3sDocumentAnnex);
            return default(PartialViewResult);
        }

        /// <summary>
        /// Gets the partial panel used to display <see cref="Nhqc3sDocumentEnclosure"/> entities associated with an
        /// <see cref="Nhqc3sDocument"/>.
        /// </summary>
        /// <param name="nhqc3sDocumentId">Data store ID of the <see cref="Nhqc3sDocument"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="Nhqc3sDocumentEnclosure"/> for the <see cref="Nhqc3sDocument"/>.
        /// </returns>
        [HttpGet]
        public PartialViewResult Nhqc3sEnclosurePanel(int nhqc3sDocumentId)
        {
            var nhqc3sDocument = UnitOfWork.GetRepository<Nhqc3sDocument>().Get(nhqc3sDocumentId);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(nhqc3sDocument, GetCurrentUser());
            var viewModel = new Nhqc3sDocumentAttachmentPartialViewModel(nhqc3sDocument, document => document.Enclosures, documentPermissionService.CanEditMetadata(nhqc3sDocument));
            return PartialView("_Nhqc3sEnclosurePanelPartial", viewModel);
        }

        /// <summary>
        /// Swaps the positions of two <see cref="Nhqc3sDocumentEnclosure"/> entities.
        /// </summary>
        /// <param name="enclosureAId">Id of the first <see cref="Nhqc3sDocumentEnclosure"/> to swap.</param>
        /// <param name="enclosureBId">Id of the second <see cref="Nhqc3sDocumentEnclosure"/> to swap.</param>
        /// <returns><see cref="Nhqc3sEnclosurePanel"/> with updated positions.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult SwapNhqc3sEnclosurePositions(int enclosureAId, int enclosureBId)
        {
            var nhqc3sDocumentEnclosureService = new Nhqc3sDocumentEnclosureService(UnitOfWork, _documentRevisionService, GetCurrentUser());

            var enclosureA = nhqc3sDocumentEnclosureService.Get(enclosureAId);
            var enclosureB = nhqc3sDocumentEnclosureService.Get(enclosureBId);

            nhqc3sDocumentEnclosureService.SwapPositions(enclosureA, enclosureB);

            return Nhqc3sEnclosurePanel(enclosureA.Nhqc3sDocument.Id);
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="Nhqc3sDocumentEnclosure"/>.
        /// </summary>
        /// <param name="nhqc3sDocumentId">
        /// ID of the <see cref="Nhqc3sDocument"/> to raise the <see cref="Nhqc3sDocumentEnclosure"/> against.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="Nhqc3sDocumentEnclosure"/>.</returns>
        [HttpGet]
        public PartialViewResult NewNhqc3sEnclosureModal(int nhqc3sDocumentId)
        {
            var nhqc3sDocument = UnitOfWork.GetRepository<Nhqc3sDocument>().Get(nhqc3sDocumentId);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(nhqc3sDocument, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(nhqc3sDocument))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + nhqc3sDocument.Id);
            }

            var viewModel = new NewNhqc3sDocumentAttachmentViewModelBuilder(UnitOfWork)
                .SetNhqc3sDocument(nhqc3sDocument)
                .Build();
            return PartialView("_NewNhqc3sEnclosureModal", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="Nhqc3sDocumentEnclosure"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to create.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult NewNhqc3sEnclosureModal(NewNhqc3sDocumentAttachmentViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                if (ModelState.IsValid == false)
                {
                    throw new ModelInvalidException();
                }

                var nhqc3sDocumentEnclosureService = new Nhqc3sDocumentEnclosureService(UnitOfWork, _documentRevisionService, GetCurrentUser());

                var newNhqc3sDocumentEnclosure = new NewNhqc3sEnclosureDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                nhqc3sDocumentEnclosureService.Save(newNhqc3sDocumentEnclosure);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
                var errorViewModel = new NewNhqc3sDocumentAttachmentViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewNhqc3sEnclosureModal", errorViewModel);
            }

            return result;
        }

        /// <summary>
        /// Gets a list of <see cref="Revision"/> that can be added as a enclosure.
        /// </summary>
        /// <param name="query">Filters to use when filtering list of <see cref="Revision"/>s.</param>
        /// <returns>JSON of <see cref="Revision"/>s that can be annexed.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult GetEnclosableRevisions(ReferenceableRevisionQueryModel query)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                var documentReferencing = GetRepository<Nhqc3sDocument>().Get(query.ContainingEntityId.Value);

                try
                {
                    var group = GetRepository<Group>().Get(query.GroupId.Value);
                    var documentType = GetRepository<DocumentType>().Get(query.DocumentTypeId.Value);

                    var nhqc3sDocumentEnclosureService = new Nhqc3sDocumentEnclosureService(UnitOfWork, _documentRevisionService, GetCurrentUser());

                    result = Json(nhqc3sDocumentEnclosureService.GetEnclosableRevisions(documentReferencing, group, documentType)
                        .Select(revision => new ReferenceableRevisionModel(revision))
                        .OrderBy(model => model.DocumentNumberForRevision));
                }
                catch (NoCurrentMeetingException)
                {
                    // If group has no current meeting, just return an empty list since there are no documents that can
                    // be referenced (this can happen and is expected, it is not an error).
                    result = new EmptyResult();
                }
            }
            else
            {
                Response.StatusCode = 400;
                result = Json(ModelState.GetErrors());
            }

            return result;
        }

        /// <summary>
        /// Gets a list of <see cref="Revision"/> that can be added as a enclosure.
        /// </summary>
        /// <param name="query">Filters to use when filtering list of <see cref="Revision"/>s.</param>
        /// <returns>JSON of <see cref="Revision"/>s that can be annexed.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult GetEnclosableRevisionsAutoCompleteResult(ReferenceableRevisionAutoCompleteQueryModel model)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                var documentReferencing = GetRepository<Nhqc3sDocument>().Get(model.ContainingEntityId.Value);

                try
                {
                    var group = GetRepository<Group>().Get(model.GroupId.Value);
                    var documentType = GetRepository<DocumentType>().Get(model.DocumentTypeId.Value);

                    var nhqc3sDocumentEnclosureService = new Nhqc3sDocumentEnclosureService(UnitOfWork, _documentRevisionService, GetCurrentUser());

                    result = Json(nhqc3sDocumentEnclosureService.GetEnclosableRevisionsSearch(documentReferencing, group, documentType, model.Query)
                        .Select(
                            revision => new
                            {
                                id = revision.Id,
                                name = revision.Document.Title
                            })
                        .OrderBy(document => document.name));
                }
                catch (NoCurrentMeetingException)
                {
                    // If group has no current meeting, just return an empty list since there are no documents that can
                    // be referenced (this can happen and is expected, it is not an error).
                    result = new EmptyResult();
                }
            }
            else
            {
                Response.StatusCode = 400;
                result = Json(ModelState.GetErrors());
            }

            return result;
        }

        /// <summary>
        /// Gets the modal contents for deleting an <see cref="Nhqc3sDocumentEnclosure"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="Nhqc3sDocumentEnclosure"/> to delete.</param>
        /// <returns>Modal contents with form to delete an <see cref="Nhqc3sDocumentEnclosure"/>.</returns>
        [HttpGet]
        public PartialViewResult DeleteNhqc3sEnclosureModal(int id)
        {
            var nhqc3sDocumentEnclosureService = new Nhqc3sDocumentEnclosureService(UnitOfWork, _documentRevisionService, GetCurrentUser());

            var nhqc3sDocumentEnclosure = nhqc3sDocumentEnclosureService.Get(id);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(nhqc3sDocumentEnclosure.Nhqc3sDocument, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(nhqc3sDocumentEnclosure.Nhqc3sDocument))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + nhqc3sDocumentEnclosure.Nhqc3sDocument.Id);
            }

            var viewModel = new DeleteNhqc3sDocumentAttachmentViewModel(nhqc3sDocumentEnclosure);
            return PartialView("_DeleteNhqc3sEnclosureModal", viewModel);
        }

        /// <summary>
        /// Processes a request to delete an <see cref="Nhqc3sDocumentEnclosure"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to delete.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult DeleteNhqc3sEnclosureModal(DeleteNhqc3sDocumentAttachmentViewModel viewModel)
        {
            var nhqc3sDocumentEnclosureService = new Nhqc3sDocumentEnclosureService(UnitOfWork, _documentRevisionService, GetCurrentUser());

            var nhqc3sDocumentEnclosure = nhqc3sDocumentEnclosureService.Get(viewModel.Id);

            nhqc3sDocumentEnclosureService.Delete(nhqc3sDocumentEnclosure);
            return default(PartialViewResult);
        }
    }
}