using System;
using System.Web.Mvc;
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
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;

namespace Nato.Cms.App.Web.Models.Documents
{
    /// <summary>
    /// Factory for constructing correct partial view results for a document.
    /// </summary>
    public class UpdateDocumentPartialViewFactory
    {
        /// <summary>
        /// The view name for updating the metadata of a <see cref="ChangeProposal"/>.
        /// </summary>
        private const string ChangeProposalUpdateViewName = "~/Views/DocumentMetadataModification/ChangeProposal/_UpdateChangeProposalMetadata.cshtml";

        /// <summary>
        /// the view name for updating the metadata of a <see cref="Ac322Document"/>.
        /// </summary>
        private const string Ac322UpdateViewName = "~/Views/DocumentMetadataModification/Ac322/_UpdateAc322Metadata.cshtml";

        /// <summary>
        /// The view name for updating the metadata of a <see cref="ChangeProposal"/>.
        /// </summary>
        private const string PaperUpdateViewName = "~/Views/DocumentMetadataModification/Paper/_UpdatePaperMetadata.cshtml";

        /// <summary>
        /// The view name for updating the metadata of a <see cref="GeneralDocument"/>.
        /// </summary>
        private const string GeneralDocumentViewName = "~/Views/DocumentMetadataModification/GeneralDocument/_UpdateGeneralDocumentMetadata.cshtml";

        /// <summary>
        /// The view name for updating the metadata of a <see cref="Nhqc3sDocument"/>.
        /// </summary>
        private const string Nhqc3sUpdateViewName = "~/Views/DocumentMetadataModification/Nhqc3s/_UpdateNhqc3sMetadata.cshtml";

        /// <summary>
        /// The view name for updating the metadata of a <see cref="ImstamDocument"/>.
        /// </summary>
        private const string ImstamUpdateViewName = "~/Views/DocumentMetadataModification/Imstam/_UpdateImstamMetadata.cshtml";

        /// <summary>
        /// The view name for updating the metadata of a <see cref="McmDocument"/>.
        /// </summary>
        private const string McmUpdateViewName = "~/Views/DocumentMetadataModification/Mcm/_UpdateMcmMetadata.cshtml";

        /// <summary>
        /// The view name for updating the metadata of a <see cref="ImswmDocument"/>.
        /// </summary>
        private const string ImswmUpdateViewName = "~/Views/DocumentMetadataModification/Imswm/_UpdateImswmMetadata.cshtml";

        /// <summary>
        /// The view name for updating the metadata of a <see cref="ImswmDocument"/>.
        /// </summary>
        private const string ImsmUpdateViewName = "~/Views/DocumentMetadataModification/Imsm/_UpdateImsmMetadata.cshtml";

        /// <summary>
        /// Unit of work for interaction with the database.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// The current user retrieving the view.
        /// </summary>
        private readonly User _currentUser;

        /// <summary>
        /// Builder to create <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        private readonly ReleasabilityEditorModelBuilder _releasabilityEditorModelBuilder;

        /// <summary>
        /// Builder to create a <see cref="ClassificationEditorModel"/>.
        /// </summary>
        private readonly ClassificationEditorModelBuilder _classificationEditorModelBuilder;

        /// <summary>
        /// Service for interaction with <see cref="Classification"/> entities.
        /// </summary>
        private readonly IClassificationService _classificationService;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDocumentPartialViewFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of work for interactions with the database.</param>
        /// <param name="currentUser">Current user that is retrieving the view.</param>
        /// <param name="classificationService">Service for interaction with <see cref="Classification"/> entities.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder to create <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder to build a <see cref="ClassificationEditorModel"/>.</param>
        public UpdateDocumentPartialViewFactory(
            UnitOfWork unitOfWork,
            User currentUser,
            IClassificationService classificationService,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
        {
            _unitOfWork = unitOfWork
                ?? throw new ArgumentNullException(nameof(unitOfWork), "Cannot be null.");
            _currentUser = currentUser
                ?? throw new ArgumentNullException(nameof(currentUser), "Cannot be null.");
            _classificationService = classificationService
                ?? throw new ArgumentNullException(nameof(classificationService), "Cannot be null.");
            _releasabilityEditorModelBuilder = releasabilityEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(releasabilityEditorModelBuilder), "Cannot be null.");
            _classificationEditorModelBuilder = classificationEditorModelBuilder
                ?? throw new ArgumentNullException(nameof(classificationEditorModelBuilder), "Cannot be null.");
        }

        /// <summary>
        /// Retrieve the view name for updating the metadata of a document.
        /// </summary>
        /// <param name="document">The document to retrieve the view name for.</param>
        /// <returns>View name for the provided <see cref="Document"/>.</returns>
        public static string GetViewNameForDocument(Document document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document), "Document cannot be null.");
            }

            var viewName = string.Empty;

            switch (document.PaperType)
            {
                case PaperType.AC322:
                    viewName = Ac322UpdateViewName;
                    break;
                case PaperType.ChangeProposal:
                    viewName = ChangeProposalUpdateViewName;
                    break;
                case PaperType.WorkingPaper:
                case PaperType.InformationPaper:
                case PaperType.Presentation:
                    viewName = PaperUpdateViewName;
                    break;
                case PaperType.GeneralDocument:
                    viewName = GeneralDocumentViewName;
                    break;
                case PaperType.NHQC3S:
                    viewName = Nhqc3sUpdateViewName;
                    break;
                case PaperType.MCM:
                    viewName = McmUpdateViewName;
                    break;
                case PaperType.IMSTAM:
                    viewName = ImstamUpdateViewName;
                    break;
                case PaperType.IMSWM:
                    viewName = ImswmUpdateViewName;
                    break;
            }

            return viewName;
        }

        /// <summary>
        /// Retrieve the <see cref="PartialViewResult"/> for a <see cref="Document"/>, based on its
        /// <see cref="Document.PaperType"/>.
        /// </summary>
        /// <param name="document">Document to retrieve partial view for.</param>
        /// <returns>Partial view result containing the details of the provided <see cref="Document"/>.</returns>
        public ViewDto GetViewForDocument(Document document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document), "Document cannot be null.");
            }

            var partialViewToReturn = default(ViewDto);

            switch (document.PaperType)
            {
                case PaperType.AC322:
                    partialViewToReturn = GetAc322PartialView(document as Ac322Document);
                    break;
                case PaperType.ChangeProposal:
                    partialViewToReturn = GetChangeProposalPartialView(document as ChangeProposal);
                    break;
                case PaperType.WorkingPaper:
                case PaperType.InformationPaper:
                case PaperType.Presentation:
                    partialViewToReturn = GetPaperPartialView(document as Paper);
                    break;
                case PaperType.GeneralDocument:
                    partialViewToReturn = GetGeneralDocumentView(document as GeneralDocument);
                    break;
                case PaperType.NHQC3S:
                    partialViewToReturn = GetNhqc3sPartialView(document as Nhqc3sDocument);
                    break;
                case PaperType.IMSTAM:
                    partialViewToReturn = GetImstamPartialView(document as ImstamDocument);
                    break;
                case PaperType.MCM:
                    partialViewToReturn = GetMcmPartialView(document as McmDocument);
                    break;
                case PaperType.IMSWM:
                    partialViewToReturn = GetImswmPartialView(document as ImswmDocument);
                    break;
                case PaperType.IMSM:
                    partialViewToReturn = GetImsmPartialView(document as ImsmDocument);
                    break;
            }

            return partialViewToReturn;
        }

        /// <summary>
        /// Retrieves the partial view result for a <see cref="Ac322Document"/>.
        /// </summary>
        /// <param name="ac322Document">Ac322 to retrieve the partial view for.</param>
        /// <returns>The partial view for a <see cref="Ac322Document"/>.</returns>
        private ViewDto GetAc322PartialView(Ac322Document ac322Document)
        {
            var builder = new UpdateAc322DetailsViewModelBuilder(_unitOfWork, _currentUser, _classificationEditorModelBuilder, _releasabilityEditorModelBuilder);
            var viewModel = builder.WithAc322Document(ac322Document).Build();

            return new ViewDto(Ac322UpdateViewName, viewModel);
        }

        /// <summary>
        /// Retrieves the partial view result for a <see cref="Nhqc3sDocument"/>.
        /// </summary>
        /// <param name="nhqc3sDocument">Nhqc3s to retrieve the partial view for.</param>
        /// <returns>The partial view for a <see cref="Nhqc3sDocument"/>.</returns>
        private ViewDto GetNhqc3sPartialView(Nhqc3sDocument nhqc3sDocument)
        {
            var builder = new UpdateNhqc3sDetailsViewModelBuilder(_unitOfWork, _currentUser, _classificationEditorModelBuilder, _releasabilityEditorModelBuilder);
            var viewModel = builder.WithNhqc3sDocument(nhqc3sDocument).Build();

            return new ViewDto(Nhqc3sUpdateViewName, viewModel);
        }

        /// <summary>
        /// Retrieves the partial view result for a <see cref="McmDocument"/>.
        /// </summary>
        /// <param name="mcmDocument">Mcm to retrieve the partial view for.</param>
        /// <returns>The partial view for a <see cref="McmDocument"/>.</returns>
        private ViewDto GetMcmPartialView(McmDocument mcmDocument)
        {
            var builder = new UpdateMcmDetailsViewModelBuilder(_unitOfWork, _currentUser, _classificationEditorModelBuilder, _releasabilityEditorModelBuilder);
            var viewModel = builder.WithMcmDocument(mcmDocument).Build();

            return new ViewDto(McmUpdateViewName, viewModel);
        }

        /// <summary>
        /// Retrieves the partial view result for a <see cref="ImstamDocument"/>.
        /// </summary>
        /// <param name="imstamDocument">Imstam to retrieve the partial view for.</param>
        /// <returns>The partial view for a <see cref="ImstamDocument"/>.</returns>
        private ViewDto GetImstamPartialView(ImstamDocument imstamDocument)
        {
            var builder = new UpdateImstamDetailsViewModelBuilder(_unitOfWork, _currentUser, _classificationEditorModelBuilder, _releasabilityEditorModelBuilder);
            var viewModel = builder.WithImstamDocument(imstamDocument).Build();

            return new ViewDto(ImstamUpdateViewName, viewModel);
        }

        /// <summary>
        /// Retrieves the partial view result for a <see cref="ImswmDocument"/>.
        /// </summary>
        /// <param name="imswmDocument">Imstam to retrieve the partial view for.</param>
        /// <returns>The partial view for a <see cref="ImswmDocument"/>.</returns>
        private ViewDto GetImswmPartialView(ImswmDocument imswmDocument)
        {
            var builder = new UpdateImswmDetailsViewModelBuilder(_unitOfWork, _currentUser, _classificationEditorModelBuilder, _releasabilityEditorModelBuilder);
            var viewModel = builder.WithImswmDocument(imswmDocument).Build();

            return new ViewDto(ImswmUpdateViewName, viewModel);
        }

        /// <summary>
        /// Retrieves the partial view result for a <see cref="ImswmDocument"/>.
        /// </summary>
        /// <param name="imsmDocument">Imsm to retrieve the partial view for.</param>
        /// <returns>The partial view for a <see cref="ImsmDocument"/>.</returns>
        private ViewDto GetImsmPartialView(ImsmDocument imsmDocument)
        {
            var builder = new UpdateImsmDetailsViewModelBuilder(_unitOfWork, _currentUser, _classificationEditorModelBuilder, _releasabilityEditorModelBuilder);
            var viewModel = builder.WithImsmDocument(imsmDocument).Build();

            return new ViewDto(ImsmUpdateViewName, viewModel);
        }

        /// <summary>
        /// Retrieve the partial view result for a <see cref="ChangeProposal"/>.
        /// </summary>
        /// <param name="changeProposal">Change Proposal to retrieve partial view for.</param>
        /// <returns>Partial View result for a <see cref="ChangeProposal"/>.</returns>
        private ViewDto GetChangeProposalPartialView(ChangeProposal changeProposal)
        {
            var builder = new UpdateChangeProposalDetailsViewModelBuilder(_unitOfWork, _currentUser, _releasabilityEditorModelBuilder, _classificationEditorModelBuilder);
            var viewModel = builder.WithChangeProposal(changeProposal).Build();

            return new ViewDto(ChangeProposalUpdateViewName, viewModel);
        }

        /// <summary>
        /// Retrieve the partial view result for a <see cref="Paper"/>.
        /// </summary>
        /// <param name="paper">Paper to retrieve partial view for.</param>
        /// <returns>Partial View result for a <see cref="Paper"/>.</returns>
        private ViewDto GetPaperPartialView(Paper paper)
        {
            var builder = new UpdatePaperDetailsViewModelBuilder(_unitOfWork, _currentUser, _classificationService, _releasabilityEditorModelBuilder, _classificationEditorModelBuilder);
            var viewModel = builder.WithPaper(paper).Build();

            return new ViewDto(PaperUpdateViewName, viewModel);
        }

        /// <summary>
        /// Retrieve the partial view result for a <see cref="GeneralDocument"/>.
        /// </summary>
        /// <param name="document">General Document to retrieve partial view for.</param>
        /// <returns>Partial view result for a <see cref="GeneralDocument"/>.</returns>
        private ViewDto GetGeneralDocumentView(GeneralDocument document)
        {
            var builder = new UpdateGeneralDocumentDetailsViewModelBuilder(_unitOfWork, _currentUser, _classificationService, _releasabilityEditorModelBuilder, _classificationEditorModelBuilder);
            var viewModel = builder.WithGeneralDocument(document).Build();

            return new ViewDto(GeneralDocumentViewName, viewModel);
        }
    }
}