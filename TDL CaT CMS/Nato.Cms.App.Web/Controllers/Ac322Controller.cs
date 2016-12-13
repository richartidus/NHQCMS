using System;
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
using Nato.Cms.Domain.Services.EntityServices.Documents;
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
        /// Service to check the permissions between the current user and a document.
        /// </summary>
        private readonly DocumentPermissionServiceFactory _documentPermissionServiceFactory;

        /// <summary>
        /// Service to use when working with <see cref="Ac322DocumentReference"/> entities.
        /// </summary>
        private readonly Ac322DocumentReferenceService _ac322DocumentReferenceService;

        /// <summary>
        /// Service to use when working with document revisions.
        /// </summary>
        private readonly IDocumentRevisionService _documentRevisionService;

        /// <summary>
        /// Service to use when working with <see cref="Ac322DocumentAnnex"/> entities.
        /// </summary>
        private readonly Ac322DocumentAnnexService _ac322DocumentAnnexService;

        /// <summary>
        /// Service to use when working with <see cref="Ac322DocumentEnclosure"/> entities.
        /// </summary>
        private readonly Ac322DocumentEnclosureService _ac322DocumentEnclosureService;

        /// <summary>
        /// Initializes a new instance of the <see cref="Ac322Controller"/> class.
        /// </summary>
        /// <param name="logger">Logger to write log messages to.</param>
        /// <param name="unitOfWork">Unit of Work to use for working with DB data.</param>
        /// <param name="documentRevisionService">Service to revision documents.</param>
        public Ac322Controller(ILogger logger, UnitOfWork unitOfWork, IDocumentRevisionService documentRevisionService)
            : base(logger, unitOfWork)
        {
            _documentPermissionServiceFactory = new DocumentPermissionServiceFactory(
                unitOfWork,
                PermissionChecker,
                documentRevisionService);
            _ac322DocumentReferenceService = new Ac322DocumentReferenceService(unitOfWork);
            _documentRevisionService = documentRevisionService;
            _ac322DocumentAnnexService = new Ac322DocumentAnnexService(unitOfWork);
            _ac322DocumentEnclosureService = new Ac322DocumentEnclosureService(unitOfWork);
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
            if (!documentPermissionService.CanEditDraft(ac322Document))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + ac322Document.Id);
            }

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
            var referenceA = _ac322DocumentReferenceService.Get(referenceAId);
            var referenceB = _ac322DocumentReferenceService.Get(referenceBId);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(referenceA.Ac322Document, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(referenceA.Ac322Document))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + referenceA.Ac322Document.Id);
            }

            _ac322DocumentReferenceService.SwapPositions(referenceA, referenceB);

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

                var ac322Document = UnitOfWork.GetRepository<Ac322Document>().Get(viewModel.Ac322DocumentId);

                var documentPermissionService =
                    _documentPermissionServiceFactory.GetServiceForDocument(ac322Document, GetCurrentUser());
                if (!documentPermissionService.CanEditDraft(ac322Document))
                {
                    throw new MissingPermissionException(
                        "User does not have permission to edit drafts of document ID: " + ac322Document.Id);
                }

                var newAc322DocumentReference = new NewAc322ReferenceDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                _ac322DocumentReferenceService.Save(newAc322DocumentReference);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
                viewModel = new NewAc322DocumentAttachmentViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewAc322ReferenceModal", viewModel);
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

                    result = Json(_ac322DocumentReferenceService.GetReferenceableRevisions(documentReferencing, group, documentType)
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
        /// Gets the modal contents for deleting an <see cref="Ac322DocumentReference"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="Ac322DocumentReference"/> to delete.</param>
        /// <returns>Modal contents with form to delete an <see cref="Ac322DocumentReference"/>.</returns>
        [HttpGet]
        public PartialViewResult DeleteAc322ReferenceModal(int id)
        {
            var ac322DocumentReference = _ac322DocumentReferenceService.Get(id);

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
            var ac322DocumentReference = _ac322DocumentReferenceService.Get(viewModel.Id);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(ac322DocumentReference.Ac322Document, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(ac322DocumentReference.Ac322Document))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + ac322DocumentReference.Ac322Document.Id);
            }

            _ac322DocumentReferenceService.Delete(ac322DocumentReference);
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
            if (!documentPermissionService.CanEditDraft(ac322Document))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + ac322Document.Id);
            }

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
            var annexA = _ac322DocumentAnnexService.Get(annexAId);
            var annexB = _ac322DocumentAnnexService.Get(annexBId);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(annexA.Ac322Document, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(annexA.Ac322Document))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + annexA.Ac322Document.Id);
            }

            _ac322DocumentAnnexService.SwapPositions(annexA, annexB);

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

                var ac322Document = UnitOfWork.GetRepository<Ac322Document>().Get(viewModel.Ac322DocumentId);

                var documentPermissionService =
                    _documentPermissionServiceFactory.GetServiceForDocument(ac322Document, GetCurrentUser());
                if (!documentPermissionService.CanEditDraft(ac322Document))
                {
                    throw new MissingPermissionException(
                        "User does not have permission to edit drafts of document ID: " + ac322Document.Id);
                }

                var newAc322DocumentAnnex = new NewAc322AnnexDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                _ac322DocumentAnnexService.Save(newAc322DocumentAnnex);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
                viewModel = new NewAc322DocumentAttachmentViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewAc322AnnexModal", viewModel);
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

                    result = Json(_ac322DocumentAnnexService.GetAnnexableRevisions(documentReferencing, group, documentType)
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
        /// Gets the modal contents for deleting an <see cref="Ac322DocumentAnnex"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="Ac322DocumentAnnex"/> to delete.</param>
        /// <returns>Modal contents with form to delete an <see cref="Ac322DocumentAnnex"/>.</returns>
        [HttpGet]
        public PartialViewResult DeleteAc322AnnexModal(int id)
        {
            var ac322DocumentAnnex = _ac322DocumentAnnexService.Get(id);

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
            var ac322DocumentAnnex = _ac322DocumentAnnexService.Get(viewModel.Id);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(ac322DocumentAnnex.Ac322Document, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(ac322DocumentAnnex.Ac322Document))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + ac322DocumentAnnex.Ac322Document.Id);
            }

            _ac322DocumentAnnexService.Delete(ac322DocumentAnnex);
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
            if (!documentPermissionService.CanEditDraft(ac322Document))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + ac322Document.Id);
            }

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
            var enclosureA = _ac322DocumentEnclosureService.Get(enclosureAId);
            var enclosureB = _ac322DocumentEnclosureService.Get(enclosureBId);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(enclosureA.Ac322Document, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(enclosureA.Ac322Document))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + enclosureA.Ac322Document.Id);
            }

            _ac322DocumentEnclosureService.SwapPositions(enclosureA, enclosureB);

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

                var ac322Document = UnitOfWork.GetRepository<Ac322Document>().Get(viewModel.Ac322DocumentId);

                var documentPermissionService =
                    _documentPermissionServiceFactory.GetServiceForDocument(ac322Document, GetCurrentUser());
                if (!documentPermissionService.CanEditDraft(ac322Document))
                {
                    throw new MissingPermissionException(
                        "User does not have permission to edit drafts of document ID: " + ac322Document.Id);
                }

                var newAc322DocumentEnclosure = new NewAc322EnclosureDomainModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();
                _ac322DocumentEnclosureService.Save(newAc322DocumentEnclosure);
            }
            catch (ModelInvalidException exception)
            {
                ModelState.AddModelErrors(exception.ModelErrors);
                viewModel = new NewAc322DocumentAttachmentViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                // Set HTTP response to Bad Request to allow handling on client side.
                Response.StatusCode = 400;
                result = PartialView("_NewAc322EnclosureModal", viewModel);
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

                    result = Json(_ac322DocumentEnclosureService.GetEnclosableRevisions(documentReferencing, group, documentType)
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
        /// Gets the modal contents for deleting an <see cref="Ac322DocumentEnclosure"/>.
        /// </summary>
        /// <param name="id">ID of the <see cref="Ac322DocumentEnclosure"/> to delete.</param>
        /// <returns>Modal contents with form to delete an <see cref="Ac322DocumentEnclosure"/>.</returns>
        [HttpGet]
        public PartialViewResult DeleteAc322EnclosureModal(int id)
        {
            var ac322DocumentEnclosure = _ac322DocumentEnclosureService.Get(id);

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
            var ac322DocumentEnclosure = _ac322DocumentEnclosureService.Get(viewModel.Id);

            var documentPermissionService =
                _documentPermissionServiceFactory.GetServiceForDocument(ac322DocumentEnclosure.Ac322Document, GetCurrentUser());
            if (!documentPermissionService.CanEditDraft(ac322DocumentEnclosure.Ac322Document))
            {
                throw new MissingPermissionException(
                    "User does not have permission to edit drafts of document ID: " + ac322DocumentEnclosure.Ac322Document.Id);
            }

            _ac322DocumentEnclosureService.Delete(ac322DocumentEnclosure);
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

                var documentPermissionService =
                    _documentPermissionServiceFactory.GetServiceForDocument(ac322Document, GetCurrentUser());
                if (!documentPermissionService.CanEditDraft(ac322Document))
                {
                    throw new MissingPermissionException(
                        "User does not have permission to edit drafts of document ID: " + ac322Document.Id);
                }

                // Update the header logo in the domain object.
                ac322Document.HeaderLogo = GetRepository<ImsHeaderLogo>().Get(viewModel.NewHeaderLogoId);

                // Fetch the current draft revision.
                var revisionToUpdate = ac322Document.GetUnpublishedRevision();

                // Check out, then back in, which will force a meta-data sync of any changes made.
                _documentRevisionService.DraftCheckOut(revisionToUpdate, GetCurrentUser());
                var fileStream = _documentRevisionService.DraftFileStream(revisionToUpdate, GetCurrentUser());
                _documentRevisionService.DraftCheckIn(
                    revisionToUpdate,
                    fileStream,
                    revisionToUpdate.DraftFile.Type,
                    GetCurrentUser(),
                    "Updated Header Logo",
                    true);

                // Save changes to the domain object.
                GetRepository<Ac322Document>().Save(ac322Document);
            }
            catch (ModelInvalidException)
            {
                viewModel = new ChangeAc322HeaderLogoViewModelBuilder(UnitOfWork)
                    .SetViewModel(viewModel)
                    .Build();

                result = PartialView("_ChangeAc322HeaderLogoModal", viewModel);
            }

            return result;
        }
    }
}