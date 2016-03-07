using System;
using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.ImsHeaderLogoService;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Models.Domain.Exceptions;

namespace Nato.Cms.App.Web.ViewConfigurationFactories
{
    /// <summary>
    /// Responsible for building an object containing information on how a view should be configured to generate a new document
    /// </summary>
    public class DocumentGenerationPartialViewConfigurationFactory
    {
        /// <summary>
        /// User the view is being built for.
        /// </summary>
        private readonly SystemUser m_currentUser;

        /// <summary>
        /// Service for accessing IMS header logos.
        /// </summary>
        private readonly IImsHeaderLogoService m_imsHeaderLogoService;

        /// <summary>
        /// Unit of work to be used by the factory.
        /// </summary>
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// Group document is being generated for.
        /// </summary>
        private Group m_Group;

        /// <summary>
        /// Responsible for building the view that will be returned to generate a document
        /// </summary>
        public DocumentGenerationPartialViewConfigurationFactory(
            UnitOfWork unitOfWork,
            SystemUser currentUser,
            IImsHeaderLogoService imsHeaderLogoService)
        {
            m_unitOfWork = unitOfWork;
            m_currentUser = currentUser;
            m_imsHeaderLogoService = imsHeaderLogoService;
        }

        /// <summary>
        /// Returns a partial view for generating a new document of a specified type
        /// </summary>
        /// <param name="documentType">Document Type being generated</param>
        /// <param name="group">Group document is being generated from</param>
        /// <returns>Appropriate Partial View</returns>
        public ViewConfiguration GetDocumentGenerationPartialViewConfiguration(DocumentType documentType, Group group)
        {
            var result = default(ViewConfiguration);

            m_Group = group;

            if (DocumentTypeSubmittedToMeetings(documentType))
            {
                CheckGroupHasMeeting();
            }

            switch (documentType.Name)
            {
                case "Working Paper":
                    result = NewPaper(
                        "_NewWorkingPaperPartial",
                        GetRepository<PaperDocumentType>().GetWorkingPaperType());
                    break;
                case "Information Paper":
                    result = NewPaper(
                        "_NewInformationPaperPartial",
                        GetRepository<PaperDocumentType>().GetInformationPaperType());
                    break;
                case "Presentation":
                    result = NewPaper(
                        "_NewPresentationPartial",
                        GetRepository<PaperDocumentType>().GetPresentationType());
                    break;
                case "Change Proposal":
                    result = NewChangeProposal();
                    break;
                case "AC/322":
                    result = NewAc322Document();
                    break;
                case "IMSTAM":
                    result = NewImstamDocument();
                    break;
                case "NHQC3S":
                    result = NewNhqc3sDocumentViewModel();
                    break;
                case "IMSWM":
                    result = NewExternalImsDocument(NewExternalImsDocumentType.IMSWM);
                    break;
                case "IMSM":
                    result = NewExternalImsDocument(NewExternalImsDocumentType.IMSM);
                    break;
                case "MCM":
                    result = NewMcmDocument();
                    break;
                default:
                    throw new NotImplementedException(
                        string.Format("Document type '{0}' is not implemented.", documentType.Name));
            }

            return result;
        }

        /// <summary>
        /// Creates a new view configuration for creating a new NHQC3S document
        /// </summary>
        /// <returns></returns>
        private ViewConfiguration NewNhqc3sDocumentViewModel()
        {
            return new ViewConfiguration()
            {
                ViewName = "_NewNhqc3sDocumentPartial",
                Model = GetNewNhqc3sDocumentViewModel(),
                Permission = Permission.CreateDgwmDocument
            };
        }

        /// <summary>
        /// Gets the model for the new NHQC3S document view
        /// </summary>
        /// <returns></returns>
        private NewNhqc3sDocumentViewModel GetNewNhqc3sDocumentViewModel()
        {
            var viewModelFactory = new NewNhqc3sDocumentViewModelFactory(
                m_unitOfWork,
                m_currentUser)
            {
                SourceGroup = m_Group
            };

            return viewModelFactory.Build();
        }

        /// <summary>
        /// Creates a view configuration for creating a new IMS document of one of the following types: IMSWM,IMSM or MCM
        /// </summary>
        /// <param name="newDocumentType"></param>
        /// <returns></returns>
        private ViewConfiguration NewExternalImsDocument(NewExternalImsDocumentType newDocumentType)
        {
            return new ViewConfiguration()
            {
                ViewName = "_NewExternalImsDocumentPartial",
                Model = GetExternalImsDocumentViewModel(newDocumentType),
                Permission = Permission.CreateDgwmDocument
            };
        }

        /// <summary>
        /// ViewConfiguration to use for new MCM documents.
        /// </summary>
        /// <returns>ViewConfiguration for creating MCM documents.</returns>
        private ViewConfiguration NewMcmDocument()
        {
            return new ViewConfiguration
            {
                ViewName = "_NewMcmPartial",
                Model = GetExternalImsDocumentViewModel(NewExternalImsDocumentType.MCM),
                Permission = Permission.CreateDgwmDocument
            };
        }

        /// <summary>
        /// Gets a populated external Ims document view model
        /// </summary>
        /// <returns>View model</returns>
        private NewExternalImsDocumentViewModel GetExternalImsDocumentViewModel(
            NewExternalImsDocumentType newDocumentType)
        {
            var viewModelFactory = new NewImsDocumentViewModelFactoryBase<NewExternalImsDocumentViewModel>(
                m_unitOfWork,
                m_currentUser)
            {
                SourceGroup = m_Group
            };

            var viewModel = viewModelFactory.Build();
            viewModel.NewDocumentType = newDocumentType;

            return viewModel;
        }

        /// <summary>
        /// Creates view configuration for an IMSTAM document
        /// </summary>
        /// <returns></returns>
        private ViewConfiguration NewImstamDocument()
        {
            return new ViewConfiguration()
            {
                ViewName = "_NewImstamPartial",
                Model = GetNewImsDocumentViewModel(),
                Permission = Permission.CreateDgwmDocument
            };
        }

        /// <summary>
        /// Gets view model for use in new Ims document views
        /// </summary>
        /// <returns></returns>
        private NewImsDocumentViewModel GetNewImsDocumentViewModel()
        {
            var viewModelFactory = new NewImsDocumentViewModelFactoryBase<NewImsDocumentViewModel>(
                m_unitOfWork,
                m_currentUser)
            {
                SourceGroup = m_Group
            };

            return viewModelFactory.Build();
        }

        /// <summary>
        /// Determines whether the document type is submitted to meetings
        /// </summary>
        /// <returns>Result of query</returns>
        private bool DocumentTypeSubmittedToMeetings(DocumentType documentType)
        {
            bool submittedToMeetings = false;
            if (documentType.GroupTypeSubmissibleTo != null)
            {
                submittedToMeetings = documentType.GroupTypeSubmissibleTo.Value == GroupType.CATLevel;
            }

            return submittedToMeetings;
        }

        /// <summary>
        /// Generates a view configuration
        /// </summary>
        /// <returns>View configuration for generating a new AC322 document</returns>
        private ViewConfiguration NewAc322Document()
        {
            return new ViewConfiguration()
            {
                ViewName = "_NewAc322Partial",
                Model = GetNewAc322DocumentviewModel(),
                Permission = Permission.CreateDgwmDocument
            };
        }

        /// <summary>
        /// Gets the view model to be displayed in the Generate AC/322 document view.
        /// </summary>
        /// <returns>New view model</returns>
        private NewAc322DocumentViewModel GetNewAc322DocumentviewModel()
        {
            var viewModelFactory = new NewAc322DocumentViewModelFactory(
                m_unitOfWork,
                m_currentUser,
                m_imsHeaderLogoService)
            {
                SourceGroup = m_Group
            };

            return viewModelFactory.Build();
        }

        /// <summary>
        /// Checks that the group has a meeting the document can be submitted to
        /// </summary>
        /// <exception cref="NoCurrentMeetingException">Thrown if there is no current meeting</exception>
        private void CheckGroupHasMeeting()
        {
            var currentMeeting = m_Group.CurrentMeeting;

            if (currentMeeting == null)
            {
                throw new NoCurrentMeetingException("There is no current meeting for the group.");
            }
        }

        /// <summary>
        /// Gets a view to create a new paper document.
        /// </summary>
        /// <param name="id">The database ID of the group the working paper is for.</param>
        /// <returns>View containing a form to generate a new working paper.</returns>
        private ViewConfiguration NewPaper(string paperPartialName, PaperDocumentType paperType)
        {
            var viewConfiguration = new ViewConfiguration()
            {
                Model = GetPaperViewModel(paperType),
                ViewName = paperPartialName,
                Permission = Permission.DocumentsCreateDraftDocuments
            };

            return viewConfiguration;
        }

        /// <summary>
        /// Produces view model for use in new paper views
        /// </summary>
        /// <param name="paperType">Paper type</param>
        /// <returns>Built view model</returns>
        private NewPaperViewModel GetPaperViewModel(PaperDocumentType paperType)
        {
            var viewModelFactory = new NewPaperViewModelFactory(m_unitOfWork, m_currentUser)
            {
                CapabilityTeam = m_Group,
                PaperType = paperType
            };

            var viewModel = viewModelFactory.Build();
            return viewModel;
        }

        /// <summary>
        /// Gets a view to create a new change proposal document.
        /// </summary>
        /// <param name="id">The database ID of the group the change proposal is for.</param>
        /// <returns>View containing a form to generate a new change proposal.</returns>
        private ViewConfiguration NewChangeProposal()
        {
            var viewConfiguration = new ViewConfiguration()
            {
                ViewName = "_NewChangeProposalPartial",
                Model = GetNewChangeProposalViewModel(),
                Permission = Permission.ChangeProposalCreate
            };

            return viewConfiguration;
        }

        /// <summary>
        /// Gets Change proposal view model for display in view
        /// </summary>
        /// <returns>New Change proposal view model</returns>
        private NewChangeProposalViewModel GetNewChangeProposalViewModel()
        {
            var changeProposalViewModelBuilder = new NewChangeProposalViewModelFactory(m_unitOfWork, m_currentUser)
            {
                Group = m_Group
            };
            var viewModel = changeProposalViewModelBuilder.Build();
            return viewModel;
        }

        /// <summary>
        /// Get a repository
        /// </summary>
        /// <typeparam name="TEntity">Entity type repository to be used with</typeparam>
        /// <returns>Generic repository</returns>
        private GenericRepository<TEntity> GetRepository<TEntity>()
            where TEntity : DataStoreEntityBase
        {
            return m_unitOfWork.GetRepository<TEntity>();
        }
    }
}
