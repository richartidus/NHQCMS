using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Extensions;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Ac322;
using Nato.Cms.App.Web.Models.Ac322.ChangeAc322HeaderLogoModal;
using Nato.Cms.App.Web.Models.Ac322.NewAc322DocumentAttachmentModal;
using Nato.Cms.App.Web.Models.Meetings.Reports.SectionHeaders.AgendaItems.References;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Ac322DocumentAttachments;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.DocumentAttachments.Ac322;
using Nato.Cms.Domain.Services.PermissionService.Documents;
using Nato.Cms.Domain.Services.PermissionService.Exceptions;
using Nato.Cms.Logging;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller for working with <see cref="Ac322Document"/> entities.
    /// </summary>
    public class Ac322Controller : CmsController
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
        /// Initializes a new instance of the <see cref="Ac322Controller"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for working with DB data.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        public Ac322Controller(ILogger logger, UnitOfWork unitOfWork, IDocumentRevisionService documentRevisionService)
            : base(logger, unitOfWork)
        {
            _documentRevisionService = documentRevisionService;
            _documentPermissionServiceFactory = new DocumentPermissionServiceFactory(
                unitOfWork,
                PermissionChecker,
                documentRevisionService);
        }

        /// <summary>
        /// Gets the partial panel used to display <see cref="Ac322DocumentReference"/> entities associated with an
        /// <see cref="Ac322Document"/>.
        /// </summary>
        /// <param name="ac322DocumentId">Data store ID of the <see cref="Ac322Document"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="Ac322DocumentReference"/> for the <see cref="Ac322Document"/>.
        /// </returns>
        [HttpGet]
        public PartialViewResult Ac322ReferencePanel(int ac322DocumentId)
        {
            var ac322Document = UnitOfWork.GetRepository<Ac322Document>().Get(ac322DocumentId);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(ac322Document, GetCurrentUser());
            var viewModel = new Ac322DocumentAttachmentPartialViewModel(ac322Document, document => document.References, documentPermissionService.CanEditMetadata(ac322Document));
            return PartialView("_Ac322ReferencePanelPartial", viewModel);
        }

        /// <summary>
        /// Swaps the positions of two <see cref="Ac322DocumentReference"/> entities.
        /// </summary>
        /// <param name="referenceAId">Id of the first <see cref="Ac322DocumentReference"/> to swap.</param>
        /// <param name="referenceBId">Id of the second <see cref="Ac322DocumentReference"/> to swap.</param>
        /// <returns><see cref="Ac322ReferencePanel"/> with updated positions.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult SwapAc322ReferencePositions(int referenceAId, int referenceBId)
        {
            var ac322DocumentReferenceService = new Ac322DocumentReferenceService(UnitOfWork, _documentRevisionService, GetCurrentUser());

            var referenceA = ac322DocumentReferenceService.Get(referenceAId);
            var referenceB = ac322DocumentReferenceService.Get(referenceBId);

            ac322DocumentReferenceService.SwapPositions(referenceA, referenceB);

            return Ac322ReferencePanel(referenceA.Ac322Document.Id);
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="Ac322DocumentReference"/>.
        /// </summary>
        /// <param name="ac322DocumentId">
        /// ID of the <see cref="Ac322Document"/> to raise the <see cref="Ac322DocumentReference"/> against.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="Ac322DocumentReference"/>.</returns>
        [HttpGet]
        public PartialViewResult NewAc322ReferenceModal(int ac322DocumentId)
        {
            var ac322Document = UnitOfWork.GetRepository<Ac322Document>().Get(ac322DocumentId);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(ac322Document, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(ac322Document))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + ac322Document.Id);
            }

            var viewModel = new NewAc322DocumentAttachmentViewModelBuilder(UnitOfWork)
                .SetAc322Document(ac322Document)
                .Build();
            return PartialView("_NewAc322ReferenceModal", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="Ac322DocumentReference"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to create.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult NewAc322ReferenceModal(NewAc322DocumentAttachmentViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                if (ModelState.IsValid == false)
                {
                    throw new ModelInvalidException();
                }

                var newAc322DocumentReference = new NewAc322ReferenceDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                var ac322DocumentReferenceService = new Ac322DocumentReferenceService(UnitOfWork, _documentRevisionService, GetCurrentUser());
                ac322DocumentReferenceService.Save(newAc322DocumentReference);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
                var errorViewModel = new NewAc322DocumentAttachmentViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewAc322ReferenceModal", errorViewModel);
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
                var documentReferencing = GetRepository<Ac322Document>().Get(query.ContainingEntityId.Value);

                try
                {
                    var group = GetRepository<Group>().Get(query.GroupId.Value);
                    var documentType = GetRepository<DocumentType>().Get(query.DocumentTypeId.Value);

                    var ac322DocumentReferenceService = new Ac322DocumentReferenceService(UnitOfWork, _documentRevisionService, GetCurrentUser());
                    result = Json(ac322DocumentReferenceService.GetReferenceableRevisions(documentReferencing, group, documentType)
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
                var documentReferencing = GetRepository<Ac322Document>().Get(model.ContainingEntityId.Value);

                try
                {
                    var group = GetRepository<Group>().Get(model.GroupId.Value);
                    var documentType = GetRepository<DocumentType>().Get(model.DocumentTypeId.Value);

                    var ac322DocumentReferenceService = new Ac322DocumentReferenceService(UnitOfWork, _documentRevisionService, GetCurrentUser());
                    result = Json(ac322DocumentReferenceService.GetReferenceableRevisionsSearch(documentReferencing, group, documentType, model.Query)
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
        /// Gets the modal contents for deleting an <see cref="Ac322DocumentReference"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="Ac322DocumentReference"/> to delete.</param>
        /// <returns>Modal contents with form to delete an <see cref="Ac322DocumentReference"/>.</returns>
        [HttpGet]
        public PartialViewResult DeleteAc322ReferenceModal(int id)
        {
            var ac322DocumentReferenceService = new Ac322DocumentReferenceService(UnitOfWork, _documentRevisionService, GetCurrentUser());
            var ac322DocumentReference = ac322DocumentReferenceService.Get(id);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(ac322DocumentReference.Ac322Document, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(ac322DocumentReference.Ac322Document))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + ac322DocumentReference.Ac322Document.Id);
            }

            var viewModel = new DeleteAc322DocumentAttachmentViewModel(ac322DocumentReference);
            return PartialView("_DeleteAc322ReferenceModal", viewModel);
        }

        /// <summary>
        /// Processes a request to delete an <see cref="Ac322DocumentReference"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to delete.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult DeleteAc322ReferenceModal(DeleteAc322DocumentAttachmentViewModel viewModel)
        {
            var ac322DocumentReferenceService = new Ac322DocumentReferenceService(UnitOfWork, _documentRevisionService, GetCurrentUser());
            var ac322DocumentReference = ac322DocumentReferenceService.Get(viewModel.Id);

            ac322DocumentReferenceService.Delete(ac322DocumentReference);
            return default(PartialViewResult);
        }

        /// <summary>
        /// Gets the partial panel used to display <see cref="Ac322DocumentAnnex"/> entities associated with an
        /// <see cref="Ac322Document"/>.
        /// </summary>
        /// <param name="ac322DocumentId">Data store ID of the <see cref="Ac322Document"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="Ac322DocumentAnnex"/> for the <see cref="Ac322Document"/>.
        /// </returns>
        [HttpGet]
        public PartialViewResult Ac322AnnexPanel(int ac322DocumentId)
        {
            var ac322Document = UnitOfWork.GetRepository<Ac322Document>().Get(ac322DocumentId);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(ac322Document, GetCurrentUser());
             var viewModel = new Ac322DocumentAttachmentPartialViewModel(ac322Document, document => document.Annexes, documentPermissionService.CanEditMetadata(ac322Document));
            return PartialView("_Ac322AnnexPanelPartial", viewModel);
        }

        /// <summary>
        /// Swaps the positions of two <see cref="Ac322DocumentAnnex"/> entities.
        /// </summary>
        /// <param name="annexAId">Id of the first <see cref="Ac322DocumentAnnex"/> to swap.</param>
        /// <param name="annexBId">Id of the second <see cref="Ac322DocumentAnnex"/> to swap.</param>
        /// <returns><see cref="Ac322AnnexPanel"/> with updated positions.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult SwapAc322AnnexPositions(int annexAId, int annexBId)
        {
            var ac322DocumentAnnexService = new Ac322DocumentAnnexService(UnitOfWork, _documentRevisionService, GetCurrentUser());

            var annexA = ac322DocumentAnnexService.Get(annexAId);
            var annexB = ac322DocumentAnnexService.Get(annexBId);

            ac322DocumentAnnexService.SwapPositions(annexA, annexB);

            return Ac322AnnexPanel(annexA.Ac322Document.Id);
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="Ac322DocumentAnnex"/>.
        /// </summary>
        /// <param name="ac322DocumentId">
        /// ID of the <see cref="Ac322Document"/> to raise the <see cref="Ac322DocumentAnnex"/> against.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="Ac322DocumentAnnex"/>.</returns>
        [HttpGet]
        public PartialViewResult NewAc322AnnexModal(int ac322DocumentId)
        {
            var ac322Document = UnitOfWork.GetRepository<Ac322Document>().Get(ac322DocumentId);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(ac322Document, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(ac322Document))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + ac322Document.Id);
            }

            var viewModel = new NewAc322DocumentAttachmentViewModelBuilder(UnitOfWork)
                .SetAc322Document(ac322Document)
                .Build();
            return PartialView("_NewAc322AnnexModal", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="Ac322DocumentAnnex"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to create.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult NewAc322AnnexModal(NewAc322DocumentAttachmentViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                if (ModelState.IsValid == false)
                {
                    throw new ModelInvalidException();
                }

                var ac322DocumentAnnexService = new Ac322DocumentAnnexService(UnitOfWork, _documentRevisionService, GetCurrentUser());

                var newAc322DocumentAnnex = new NewAc322AnnexDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                ac322DocumentAnnexService.Save(newAc322DocumentAnnex);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
                var errorViewModel = new NewAc322DocumentAttachmentViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewAc322AnnexModal", errorViewModel);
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
                var documentReferencing = GetRepository<Ac322Document>().Get(query.ContainingEntityId.Value);

                try
                {
                    var group = GetRepository<Group>().Get(query.GroupId.Value);
                    var documentType = GetRepository<DocumentType>().Get(query.DocumentTypeId.Value);

                    var ac322DocumentAnnexService = new Ac322DocumentAnnexService(UnitOfWork, _documentRevisionService, GetCurrentUser());

                    result = Json(ac322DocumentAnnexService.GetAnnexableRevisions(documentReferencing, group, documentType)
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
                var documentReferencing = GetRepository<Ac322Document>().Get(model.ContainingEntityId.Value);

                try
                {
                    var group = GetRepository<Group>().Get(model.GroupId.Value);
                    var documentType = GetRepository<DocumentType>().Get(model.DocumentTypeId.Value);

                    var ac322DocumentAnnexService = new Ac322DocumentAnnexService(UnitOfWork, _documentRevisionService, GetCurrentUser());

                    result = Json(ac322DocumentAnnexService.GetAnnexableRevisionsSearch(documentReferencing, group, documentType, model.Query)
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
        /// Gets the modal contents for deleting an <see cref="Ac322DocumentAnnex"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="Ac322DocumentAnnex"/> to delete.</param>
        /// <returns>Modal contents with form to delete an <see cref="Ac322DocumentAnnex"/>.</returns>
        [HttpGet]
        public PartialViewResult DeleteAc322AnnexModal(int id)
        {
            var ac322DocumentAnnexService = new Ac322DocumentAnnexService(UnitOfWork, _documentRevisionService, GetCurrentUser());
            var ac322DocumentAnnex = ac322DocumentAnnexService.Get(id);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(ac322DocumentAnnex.Ac322Document, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(ac322DocumentAnnex.Ac322Document))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + ac322DocumentAnnex.Ac322Document.Id);
            }

            var viewModel = new DeleteAc322DocumentAttachmentViewModel(ac322DocumentAnnex);
            return PartialView("_DeleteAc322AnnexModal", viewModel);
        }

        /// <summary>
        /// Processes a request to delete an <see cref="Ac322DocumentAnnex"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to delete.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult DeleteAc322AnnexModal(DeleteAc322DocumentAttachmentViewModel viewModel)
        {
            var ac322DocumentAnnexService = new Ac322DocumentAnnexService(UnitOfWork, _documentRevisionService, GetCurrentUser());
            var ac322DocumentAnnex = ac322DocumentAnnexService.Get(viewModel.Id);

            ac322DocumentAnnexService.Delete(ac322DocumentAnnex);
            return default(PartialViewResult);
        }

        /// <summary>
        /// Gets the partial panel used to display <see cref="Ac322DocumentEnclosure"/> entities associated with an
        /// <see cref="Ac322Document"/>.
        /// </summary>
        /// <param name="ac322DocumentId">Data store ID of the <see cref="Ac322Document"/>.</param>
        /// <returns>
        /// Populated partial view of <see cref="Ac322DocumentEnclosure"/> for the <see cref="Ac322Document"/>.
        /// </returns>
        [HttpGet]
        public PartialViewResult Ac322EnclosurePanel(int ac322DocumentId)
        {
            var ac322Document = UnitOfWork.GetRepository<Ac322Document>().Get(ac322DocumentId);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(ac322Document, GetCurrentUser());
            var viewModel = new Ac322DocumentAttachmentPartialViewModel(ac322Document, document => document.Enclosures, documentPermissionService.CanEditMetadata(ac322Document));
            return PartialView("_Ac322EnclosurePanelPartial", viewModel);
        }

        /// <summary>
        /// Swaps the positions of two <see cref="Ac322DocumentEnclosure"/> entities.
        /// </summary>
        /// <param name="enclosureAId">Id of the first <see cref="Ac322DocumentEnclosure"/> to swap.</param>
        /// <param name="enclosureBId">Id of the second <see cref="Ac322DocumentEnclosure"/> to swap.</param>
        /// <returns><see cref="Ac322EnclosurePanel"/> with updated positions.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        public PartialViewResult SwapAc322EnclosurePositions(int enclosureAId, int enclosureBId)
        {
            var ac322DocumentEnclosureService = new Ac322DocumentEnclosureService(UnitOfWork, _documentRevisionService, GetCurrentUser());

            var enclosureA = ac322DocumentEnclosureService.Get(enclosureAId);
            var enclosureB = ac322DocumentEnclosureService.Get(enclosureBId);

            ac322DocumentEnclosureService.SwapPositions(enclosureA, enclosureB);

            return Ac322EnclosurePanel(enclosureA.Ac322Document.Id);
        }

        /// <summary>
        /// Gets the modal contents for creating a new <see cref="Ac322DocumentEnclosure"/>.
        /// </summary>
        /// <param name="ac322DocumentId">
        /// ID of the <see cref="Ac322Document"/> to raise the <see cref="Ac322DocumentEnclosure"/> against.
        /// </param>
        /// <returns>Modal contents with form to create new <see cref="Ac322DocumentEnclosure"/>.</returns>
        [HttpGet]
        public PartialViewResult NewAc322EnclosureModal(int ac322DocumentId)
        {
            var ac322Document = UnitOfWork.GetRepository<Ac322Document>().Get(ac322DocumentId);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(ac322Document, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(ac322Document))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + ac322Document.Id);
            }

            var viewModel = new NewAc322DocumentAttachmentViewModelBuilder(UnitOfWork)
                .SetAc322Document(ac322Document)
                .Build();
            return PartialView("_NewAc322EnclosureModal", viewModel);
        }

        /// <summary>
        /// Processes a request to create a new <see cref="Ac322DocumentEnclosure"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to create.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult NewAc322EnclosureModal(NewAc322DocumentAttachmentViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                if (ModelState.IsValid == false)
                {
                    throw new ModelInvalidException();
                }

                var ac322DocumentEnclosureService = new Ac322DocumentEnclosureService(UnitOfWork, _documentRevisionService, GetCurrentUser());

                var newAc322DocumentEnclosure = new NewAc322EnclosureDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                ac322DocumentEnclosureService.Save(newAc322DocumentEnclosure);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
                var errorViewModel = new NewAc322DocumentAttachmentViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewAc322EnclosureModal", errorViewModel);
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
                var documentReferencing = GetRepository<Ac322Document>().Get(query.ContainingEntityId.Value);

                try
                {
                    var group = GetRepository<Group>().Get(query.GroupId.Value);
                    var documentType = GetRepository<DocumentType>().Get(query.DocumentTypeId.Value);

                    var ac322DocumentEnclosureService = new Ac322DocumentEnclosureService(UnitOfWork, _documentRevisionService, GetCurrentUser());

                    result = Json(ac322DocumentEnclosureService.GetEnclosableRevisions(documentReferencing, group, documentType)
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
                var documentReferencing = GetRepository<Ac322Document>().Get(model.ContainingEntityId.Value);

                try
                {
                    var group = GetRepository<Group>().Get(model.GroupId.Value);
                    var documentType = GetRepository<DocumentType>().Get(model.DocumentTypeId.Value);

                    var ac322DocumentEnclosureService = new Ac322DocumentEnclosureService(UnitOfWork, _documentRevisionService, GetCurrentUser());

                    result = Json(ac322DocumentEnclosureService.GetEnclosableRevisionsSearch(documentReferencing, group, documentType, model.Query)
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
        /// Gets the modal contents for deleting an <see cref="Ac322DocumentEnclosure"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="Ac322DocumentEnclosure"/> to delete.</param>
        /// <returns>Modal contents with form to delete an <see cref="Ac322DocumentEnclosure"/>.</returns>
        [HttpGet]
        public PartialViewResult DeleteAc322EnclosureModal(int id)
        {
            var ac322DocumentEnclosureService = new Ac322DocumentEnclosureService(UnitOfWork, _documentRevisionService, GetCurrentUser());

            var ac322DocumentEnclosure = ac322DocumentEnclosureService.Get(id);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(ac322DocumentEnclosure.Ac322Document, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(ac322DocumentEnclosure.Ac322Document))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + ac322DocumentEnclosure.Ac322Document.Id);
            }

            var viewModel = new DeleteAc322DocumentAttachmentViewModel(ac322DocumentEnclosure);
            return PartialView("_DeleteAc322EnclosureModal", viewModel);
        }

        /// <summary>
        /// Processes a request to delete an <see cref="Ac322DocumentEnclosure"/>.
        /// </summary>
        /// <param name="viewModel">Details of the item to delete.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public PartialViewResult DeleteAc322EnclosureModal(DeleteAc322DocumentAttachmentViewModel viewModel)
        {
            var ac322DocumentEnclosureService = new Ac322DocumentEnclosureService(UnitOfWork, _documentRevisionService, GetCurrentUser());

            var ac322DocumentEnclosure = ac322DocumentEnclosureService.Get(viewModel.Id);

            ac322DocumentEnclosureService.Delete(ac322DocumentEnclosure);
            return default(PartialViewResult);
        }

        /// <summary>
        /// Gets the modal contents for changing the <see cref="ImsHeaderLogo"/> of an <see cref="Ac322Document"/>.
        /// </summary>
        /// <param name="ac322DocumentId">
        /// ID of the <see cref="Ac322Document"/> to change the header of.
        /// </param>
        /// <returns>Modal contents with form to change header.</returns>
        [HttpGet]
        public PartialViewResult ChangeAc322HeaderLogoModal(int ac322DocumentId)
        {
            var ac322Document = UnitOfWork.GetRepository<Ac322Document>().Get(ac322DocumentId);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(ac322Document, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(ac322Document))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + ac322Document.Id);
            }

            var viewModel = new ChangeAc322HeaderLogoViewModelBuilder(UnitOfWork)
                .SetAc322Document(ac322Document)
                .Build();

            return PartialView("_ChangeAc322HeaderLogoModal", viewModel);
        }

        /// <summary>
        /// Processes a request to change the <see cref="ImsHeaderLogo"/> of an <see cref="Ac322Document"/>.
        /// </summary>
        /// <param name="viewModel">Details of the logo change.</param>
        /// <returns>200 on success, 400 and form view on model error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangeAc322HeaderLogoModal(ChangeAc322HeaderLogoViewModel viewModel)
        {
            var result = default(PartialViewResult);

            try
            {
                if (ModelState.IsValid == false)
                {
                    throw new ModelInvalidException();
                }

                var ac322Document = UnitOfWork.GetRepository<Ac322Document>().Get(viewModel.Ac322DocumentId);

                // Update the header logo in the domain object.
                ac322Document.HeaderLogo = GetRepository<ImsHeaderLogo>().Get(viewModel.NewHeaderLogoId);

                // Resync the current draft revision metadata.
                var revisionToUpdate = ac322Document.GetUnpublishedRevision();
                _documentRevisionService.DraftResyncMetadata(revisionToUpdate, GetCurrentUser());

                // Save changes to the domain object.
                GetRepository<Ac322Document>().Save(ac322Document);
            }
            catch (ModelInvalidException)
            {
                var errorViewModel = new ChangeAc322HeaderLogoViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                result = PartialView("_ChangeAc322HeaderLogoModal", errorViewModel);
            }

            return result;
        }
    }
}