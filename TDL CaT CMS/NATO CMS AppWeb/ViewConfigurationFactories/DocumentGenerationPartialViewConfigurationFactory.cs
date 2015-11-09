using System;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Data;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services.DocumentService;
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
        /// Group document is being generated for.
        /// </summary>
        private CapabilityTeam m_capabilityTeam;

        /// <summary>
        /// Unit of work to be used by the factory.
        /// </summary>
        private readonly UnitOfWork m_unitOfWork;

        /// <summary>
        /// User the view is being built for.
        /// </summary>
        private readonly SystemUser m_currentUser;

        /// <summary>
        /// Responsible for building the view that will be returned to generate a document
        /// </summary>
        public DocumentGenerationPartialViewConfigurationFactory(UnitOfWork unitOfWork, SystemUser currentUser)
        {
            m_unitOfWork = unitOfWork;
            m_currentUser = currentUser;
        }

        /// <summary>
        /// Returns a partial view for generating a new document of a specified type
        /// </summary>
        /// <param name="documentType">Document Type being generated</param>
        /// <param name="group">Group document is being generated from</param>
        /// <returns>Appropriate Partial View</returns>
        public ViewConfiguration GetDocumentGenerationPartialViewConfiguration(DocumentType documentType, CapabilityTeam group)
        {
            var result = default(ViewConfiguration);

            m_capabilityTeam = group;
            CheckGroupHasMeeting();

            switch (documentType.Name)
            {
                case "Working Paper":
                    result = NewPaper("_NewWorkingPaperPartial", GetRepository<PaperDocumentType>().GetWorkingPaperType());
                    break;
                case "Information Paper":
                    result = NewPaper("_NewInformationPaperPartial", GetRepository<PaperDocumentType>().GetInformationPaperType());
                    break;
                case "Change Proposal":
                    result = NewChangeProposal();
                    break;
                case "AC/322":
                    result = NewAc322Document();
                    break;
            }

            return result;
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
                Permission = Permission.CreateAc322Document
            };
        }

        private NewAc322DocumentviewModel GetNewAc322DocumentviewModel()
        {
            var model = new NewAc322DocumentviewModel();

            var currentYear = DateTime.UtcNow.Year;
            var validYears = new int[3] {currentYear,currentYear-1, currentYear-2 };
            model.ValidYears = new SelectList(validYears,currentYear);

            var communities =
                GetRepository<Community>()
                    .Get(community => community.IsNatoCommunity || community.Abbreviation == "EAPC");

            model.Communities = new SelectList(communities,"Id","Abbreviation");

            var targetSubstructures =
                GetRepository<Group>()
                    .Get(group => group.GroupType == GroupType.Board || group.GroupType == GroupType.CAP);

            model.TargetSubstructures = new SelectList(targetSubstructures,"Id","Name");


            return model;
        }

        /// <summary>
        /// Checks that the group has a meeting the document can be submitted to
        /// </summary>
        /// <exception cref="NoCurrentMeetingException">Thrown if there is no current meeting</exception>
        private void CheckGroupHasMeeting()
        {
            var currentMeeting = m_capabilityTeam.CurrentMeeting;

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
                CapabilityTeam = m_capabilityTeam,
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
                CapabilityTeam = m_capabilityTeam
            };
            var viewModel = changeProposalViewModelBuilder.Build();
            return viewModel;
        }

        /// <summary>
        /// Get a repository
        /// </summary>
        /// <typeparam name="TEntity">Entity type repository to be used with</typeparam>
        /// <returns>Generic repository</returns>
        private GenericRepository<TEntity> GetRepository<TEntity>() where TEntity : DataStoreEntityBase
        {
            return m_unitOfWork.GetRepository<TEntity>();
        }

    }
}