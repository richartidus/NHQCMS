using System;
using Nato.Cms.App.Web.Models.Editors.ClassificationEditor;
using Nato.Cms.App.Web.Models.Editors.ReleasabilityEditor;
using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Models.Enums;
using Nato.Cms.Domain.Models.Exceptions;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.ImsHeaderLogoFileSystemService;

namespace Nato.Cms.App.Web.ViewConfigurationFactories
{
    /// <summary>
    /// Builds an object containing information on how a view should be configured to generate a new document.
    /// </summary>
    public class DocumentGenerationPartialViewConfigurationFactory
    {
        /// <summary>
        /// User the view is being built for.
        /// </summary>
        private readonly User _currentUser;

        /// <summary>
        /// Service for accessing IMS header logos.
        /// </summary>
        private readonly ImsHeaderLogoService _imsHeaderLogoService;

        /// <summary>
        /// Unit of work to be used by the factory.
        /// </summary>
        private readonly UnitOfWork _unitOfWork;

        /// <summary>
        /// Group the document is being generated for.
        /// </summary>
        private readonly Group _group;

        /// <summary>
        /// Builder for <see cref="ReleasabilityEditorModel"/>.
        /// </summary>
        private readonly ReleasabilityEditorModelBuilder _releasabilityEditorModelBuilder;

        /// <summary>
        /// Builder for <see cref="ClassificationEditorModel"/>
        /// </summary>
        private readonly ClassificationEditorModelBuilder _classificationEditorModelBuilder;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentGenerationPartialViewConfigurationFactory"/> class.
        /// </summary>
        /// <param name="unitOfWork">Unit of Work to use for data access.</param>
        /// <param name="currentUser">The user creating a new document.</param>
        /// <param name="imsHeaderLogoService">Service to use when working with IMS header logos.</param>
        /// <param name="group">Group document is being generated from.</param>
        /// <param name="releasabilityEditorModelBuilder">Builder for <see cref="ReleasabilityEditorModel"/>.</param>
        /// <param name="classificationEditorModelBuilder">Builder for <see cref="ClassificationEditorModel"/>.</param>
        public DocumentGenerationPartialViewConfigurationFactory(
            UnitOfWork unitOfWork,
            User currentUser,
            IImsHeaderLogoFileService imsHeaderLogoService,
            Group group,
            ReleasabilityEditorModelBuilder releasabilityEditorModelBuilder,
            ClassificationEditorModelBuilder classificationEditorModelBuilder)
        {
            _unitOfWork = unitOfWork;
            _currentUser = currentUser;
            _imsHeaderLogoService = new ImsHeaderLogoService(unitOfWork, imsHeaderLogoService);
            _group = group;
            _releasabilityEditorModelBuilder = releasabilityEditorModelBuilder;
            _classificationEditorModelBuilder = classificationEditorModelBuilder;
        }

        /// <summary>
        /// Returns a partial view for generating a new document of a specified type.
        /// </summary>
        /// <param name="documentType">Document Type being generated.</param>
        /// <returns>Appropriate Partial View.</returns>
        public ViewConfiguration GetDocumentGenerationPartialViewConfiguration(DocumentType documentType)
        {
            var result = default(ViewConfiguration);

            if (DocumentTypeSubmittedToMeetings(documentType))
            {
                CheckGroupHasMeeting();
            }

            switch (documentType.Name)
            {
                case DocumentTypeRepository.WorkingPaper:
                    result = NewPaper(
                        "_NewWorkingPaperPartial",
                        _unitOfWork.GetRepository<PaperDocumentType>().GetWorkingPaperType());
                    break;
                case DocumentTypeRepository.InformationPaper:
                    result = NewPaper(
                        "_NewInformationPaperPartial",
                        _unitOfWork.GetRepository<PaperDocumentType>().GetInformationPaperType());
                    break;
                case DocumentTypeRepository.Presentation:
                    result = NewPaper(
                        "_NewPresentationPartial",
                        _unitOfWork.GetRepository<PaperDocumentType>().GetPresentationType());
                    break;
                case DocumentTypeRepository.ChangeProposal:
                    result = NewChangeProposal();
                    break;
                case DocumentTypeRepository.GeneralDocument:
                    result = NewGeneralDocument();
                    break;
                case DocumentTypeRepository.Ac322Document:
                    result = NewAc322Document();
                    break;
                case DocumentTypeRepository.ImstamDocument:
                    result = NewImstamDocument();
                    break;
                case DocumentTypeRepository.Nhqc3sDocument:
                    result = NewNhqc3sDocumentViewModel();
                    break;
                case DocumentTypeRepository.ImswmDocument:
                    result = NewExternalImsDocument(NewExternalImsDocumentType.IMSWM);
                    break;
                case DocumentTypeRepository.ImsmDocument:
                    result = NewExternalImsDocument(NewExternalImsDocumentType.IMSM);
                    break;
                case DocumentTypeRepository.McmDocument:
                    result = NewMcmDocument();
                    break;
                default:
                    throw new NotImplementedException(
                        string.Format("Document type '{0}' is not implemented.", documentType.Name));
            }

            return result;
        }

        /// <summary>
        /// Creates a new view configuration for creating a new NHQC3S document.
        /// </summary>
        /// <returns>View configuration for new NHQC3S documents.</returns>
        private ViewConfiguration NewNhqc3sDocumentViewModel()
        {
            return new ViewConfiguration
            {
                ViewName = "_NewNhqc3sDocumentPartial",
                Model = GetNewNhqc3sDocumentViewModel(),
                Permission = Permission.CreateDgwmDocument
            };
        }

        /// <summary>
        /// Gets the model for the new NHQC3S document view.
        /// </summary>
        /// <returns>View model for new NHQC3S documents.</returns>
        private NewNhqc3sDocumentViewModel GetNewNhqc3sDocumentViewModel()
        {
            var viewModelFactory = new NewNhqc3sDocumentViewModelFactory(
                _unitOfWork,
                _currentUser,
                _group,
                _releasabilityEditorModelBuilder,
                _classificationEditorModelBuilder);

            return viewModelFactory.Build();
        }

        /// <summary>
        /// Creates a view configuration for creating a new IMS document of one of the following types: IMSWM, IMSM or MCM.
        /// </summary>
        /// <param name="newDocumentType">Type of IMS document being created.</param>
        /// <returns>View configuration for the provided IMS document type.</returns>
        private ViewConfiguration NewExternalImsDocument(NewExternalImsDocumentType newDocumentType)
        {
            return new ViewConfiguration
            {
                ViewName = "_NewExternalImsDocumentPartial",
                Model = GetExternalImsDocumentViewModel(newDocumentType),
                Permission = Permission.CreateDgwmDocument
            };
        }

        /// <summary>
        /// Creates a view configuration for new MCM documents.
        /// </summary>
        /// <returns>View configuration for creating MCM documents.</returns>
        private ViewConfiguration NewMcmDocument()
        {
            return new ViewConfiguration
            {
                ViewName = "_NewMcmPartial",
                Model = GetNewMcmDocumentViewModel(),
                Permission = Permission.CreateDgwmDocument
            };
        }

        /// <summary>
        /// Gets a populated external MCM document view model.
        /// </summary>
        /// <returns>Populated MCM document view model.</returns>
        private NewMcmDocumentViewModel GetNewMcmDocumentViewModel()
        {
            var viewModelFactory = new NewMcmDocumentViewModelFactory(
                _unitOfWork,
                _currentUser,
                _group,
                _releasabilityEditorModelBuilder,
                _classificationEditorModelBuilder);
            var viewModel = viewModelFactory.Build();

            return viewModel;
        }

        /// <summary>
        /// Gets a populated external IMS document view model.
        /// </summary>
        /// <param name="newDocumentType">Type of IMS document being created.</param>
        /// <returns>View model for external IMS documents.</returns>
        private NewExternalImsDocumentViewModel GetExternalImsDocumentViewModel(
            NewExternalImsDocumentType newDocumentType)
        {
            var viewModelFactory = new NewImsDocumentViewModelFactoryBase<NewExternalImsDocumentViewModel>(
                _unitOfWork,
                _currentUser,
                _group,
                _releasabilityEditorModelBuilder,
                _classificationEditorModelBuilder);

            var viewModel = viewModelFactory.Build();
            viewModel.NewDocumentType = newDocumentType;

            return viewModel;
        }

        /// <summary>
        /// Creates a view configuration for new IMSTAM documents.
        /// </summary>
        /// <returns>View configuration for creating IMSTAM documents.</returns>
        private ViewConfiguration NewImstamDocument()
        {
            return new ViewConfiguration
            {
                ViewName = "_NewImstamPartial",
                Model = GetNewImsDocumentViewModel(),
                Permission = Permission.CreateDgwmDocument
            };
        }

        /// <summary>
        /// Gets view model for use in new IMS document views.
        /// </summary>
        /// <returns>View model to use when generating new IMS documents.</returns>
        private NewImsDocumentViewModel GetNewImsDocumentViewModel()
        {
            var viewModelFactory = new NewImsDocumentViewModelFactoryBase<NewImsDocumentViewModel>(
                _unitOfWork,
                _currentUser,
                _group,
                _releasabilityEditorModelBuilder,
                _classificationEditorModelBuilder);

            return viewModelFactory.Build();
        }

        /// <summary>
        /// Determines whether the document type is submitted to meetings.
        /// </summary>
        /// <param name="documentType">Type of document being checked.</param>
        /// <returns>True if the document type must be submitted against a meeting, false otherwise.</returns>
        private bool DocumentTypeSubmittedToMeetings(DocumentType documentType)
        {
            return documentType.RequiresMeeting;
        }

        /// <summary>
        /// Creates a view configuration for new AC/322 documents.
        /// </summary>
        /// <returns>View configuration for creating AC/322 documents.</returns>
        private ViewConfiguration NewAc322Document()
        {
            return new ViewConfiguration
            {
                ViewName = "_NewAc322Partial",
                Model = GetNewAc322DocumentviewModel(),
                Permission = Permission.CreateDgwmDocument
            };
        }

        /// <summary>
        /// Gets the view model to be displayed in the Generate AC/322 document view.
        /// </summary>
        /// <returns>View model for AC/322 document creation.</returns>
        private NewAc322DocumentViewModel GetNewAc322DocumentviewModel()
        {
            var viewModelFactory = new NewAc322DocumentViewModelFactory(
                _unitOfWork,
                _currentUser,
                _group,
                _imsHeaderLogoService,
                _releasabilityEditorModelBuilder,
                _classificationEditorModelBuilder);

            return viewModelFactory.Build();
        }

        /// <summary>
        /// Checks that the group has a meeting the document can be submitted to.
        /// </summary>
        /// <exception cref="NoCurrentMeetingException">Thrown if there is no current meeting.</exception>
        private void CheckGroupHasMeeting()
        {
            var currentMeeting = _group.CurrentMeeting;

            if (currentMeeting == null)
            {
                throw new NoCurrentMeetingException("There is no current meeting for the group.");
            }
        }

        /// <summary>
        /// Creates a view configuration for new Paper documents.
        /// </summary>
        /// <param name="paperPartialName">The name of the view to use.</param>
        /// <param name="paperType">Type of paper being generated.</param>
        /// <returns>View configuration for creating Paper documents.</returns>
        private ViewConfiguration NewPaper(string paperPartialName, PaperDocumentType paperType)
        {
            var viewConfiguration = new ViewConfiguration
            {
                Model = GetPaperViewModel(paperType),
                ViewName = paperPartialName,
                Permission = Permission.DocumentsCreateDraftDocuments
            };

            return viewConfiguration;
        }

        /// <summary>
        /// Produces view model for use in new paper views.
        /// </summary>
        /// <param name="paperType">Paper type.</param>
        /// <returns>Built view model.</returns>
        private NewPaperViewModel GetPaperViewModel(PaperDocumentType paperType)
        {
            var viewModelFactory = new NewPaperViewModelFactory(
                _unitOfWork,
                _currentUser,
                _group,
                _releasabilityEditorModelBuilder,
                _classificationEditorModelBuilder)
            {
                PaperType = paperType
            };

            var viewModel = viewModelFactory.Build();
            return viewModel;
        }

        /// <summary>
        /// Creates a view configuration for new Change Proposal documents.
        /// </summary>
        /// <returns>View configuration for creating Change Proposal documents.</returns>
        private ViewConfiguration NewChangeProposal()
        {
            var viewConfiguration = new ViewConfiguration
            {
                ViewName = "_NewChangeProposalPartial",
                Model = GetNewChangeProposalViewModel(),
                Permission = Permission.ChangeProposalCreate
            };

            return viewConfiguration;
        }

        /// <summary>
        /// Gets Change proposal view model for display in view.
        /// </summary>
        /// <returns>New Change proposal view model.</returns>
        private NewChangeProposalViewModel GetNewChangeProposalViewModel()
        {
            var changeProposalViewModelBuilder = new NewChangeProposalViewModelFactory(
                _unitOfWork,
                _currentUser,
                _group,
                _releasabilityEditorModelBuilder,
                _classificationEditorModelBuilder);
            var viewModel = changeProposalViewModelBuilder.Build();
            return viewModel;
        }

        /// <summary>
        /// Return the <see cref="ViewConfiguration"/> for creating a General Document.
        /// </summary>
        /// <returns>View Configuration for creating a General Document.</returns>
        private ViewConfiguration NewGeneralDocument()
        {
            var viewConfiguration = new ViewConfiguration
            {
                ViewName = "_NewGeneralDocumentPartial",
                Model = GetNewGeneralDocumentViewModel(),
                Permission = Permission.DocumentsCreateDraftDocuments
            };

            return viewConfiguration;
        }

        /// <summary>
        /// Gets <see cref="NewGeneralDocumentViewModel"/> for display in view.
        /// </summary>
        /// <returns>New General document view model.</returns>
        private NewGeneralDocumentViewModel GetNewGeneralDocumentViewModel()
        {
            var generalDocumentViewModelBuilder = new NewGeneralDocumentViewModelBuilder(
                _unitOfWork,
                _currentUser,
                _group,
                _releasabilityEditorModelBuilder,
                _classificationEditorModelBuilder);
            return generalDocumentViewModelBuilder.Build();
        }
    }
}
