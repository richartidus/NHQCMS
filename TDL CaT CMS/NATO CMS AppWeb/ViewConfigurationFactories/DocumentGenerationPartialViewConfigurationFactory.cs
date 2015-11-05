using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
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
        private CapabilityTeam m_Group;

        /// <summary>
        /// Unit of work to be used by the factory.
        /// </summary>
        private UnitOfWork m_unitOfWork;

        /// <summary>
        /// User the view is being built for.
        /// </summary>
        private SystemUser m_currentUser;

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

            m_Group = group;
            CheckGroupHasMeeting();

            switch (documentType.Name)
            {
                case "Working Paper":
                    result = NewWorkingPaper();
                    break;
                case "Information Paper":
                    result = NewInformationPaper();
                    break;
                case "Change Proposal":
                    result = NewChangeProposal();
                    break;
            }

            return result;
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
        /// Gets a view to create a new working paper document.
        /// </summary>
        /// <param name="id">The database ID of the group the working paper is for.</param>
        /// <returns>View containing a form to generate a new working paper.</returns>
        private ViewConfiguration NewWorkingPaper()
        {
            var viewConfiguration = new ViewConfiguration()
            {
                Model =
                    PopulateNewWorkingInformationPaperViewModel(m_Group.Id,
                        GetRepository<PaperDocumentType>().GetWorkingPaperType()),
                ViewName = "_NewWorkingPaperPartial",
                Permission = Permission.DocumentsCreateDraftDocuments
            };

            return viewConfiguration;
        }

        /// <summary>
        /// Gets a view to create a new information paper document.
        /// </summary>
        /// <param name="id">The database ID of the group the information paper is for.</param>
        /// <returns>View containing a form to generate a new information paper.</returns>
        private ViewConfiguration NewInformationPaper()
        {
            var viewConfiguration = new ViewConfiguration()
            {
                Model = PopulateNewWorkingInformationPaperViewModel(m_Group.Id,
                    GetRepository<PaperDocumentType>().GetInformationPaperType()),
                ViewName = "_NewInformationPaperPartial",
                Permission = Permission.DocumentsCreateDraftDocuments
            };

            return viewConfiguration;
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
                Model = PopulateNewChangeProposalViewModel(m_Group.Id),
                Permission = Permission.ChangeProposalCreate
            };

            return viewConfiguration;
        }

        /// <summary>
        /// Populates the NewChangeProposalViewModel with data needed by the view.
        /// </summary>
        /// <param name="groupId">The ID of the group the view is for.</param>
        /// <returns>View model with data populated.</returns>
        private NewChangeProposalViewModel PopulateNewChangeProposalViewModel(int groupId)
        {
            var model = new NewChangeProposalViewModel
            {
                GroupId = groupId
            };

            return PopulateNewChangeProposalViewModel(model);
        }

        private NewChangeProposalViewModel PopulateNewChangeProposalViewModel(NewChangeProposalViewModel model)
        {
            var group = GetRepository<CapabilityTeam>().Get(model.GroupId);

            var releasabilityHelper = new ReleasabilityHelper(m_currentUser, GetRepository<Releasability>());
            var releasabilityMembersHelper = new ReleasabilityMembersHelper(GetRepository<Community>(), GetRepository<Nation>());
            var originatorsChoiceViewModelModal = new ReleasabilityMembersViewModelModal()
            {
                Members = releasabilityMembersHelper.PopulateCommunityNations(new ReleasabilityMembersViewModel(), GetRepository<Community>().GetNatoCommunity(), m_currentUser.Nationality)
            };
            var populatedModel = new NewChangeProposalViewModel
            {
                Classifications = GetClassificationsSelectList(),
                Releasabilities = releasabilityHelper.GetReleasabilitiesSelectList(),
                OriginatorsChoiceReleasability = GetRepository<Releasability>().GetOriginatorsChoice(),
                OriginatorsChoice = originatorsChoiceViewModelModal,
                GroupId = group.Id,
                GroupName = group.Name,
                ExistingMultiLinkNumbers = GetExistingMultiLinkNumbersSelectList(),
                ConfigurationItems = GetConfigurationItemsSelectList(group.Id)
            };

            return populatedModel;
        }

        /// <summary>
        /// Gets a SelectList of configuration items ordered by name.
        /// </summary>
        /// <param name="groupId">The ID of the group the configuration items belong to.</param>
        /// <returns>SelectList of configuration items ordered by name.</returns>
        private SelectList GetConfigurationItemsSelectList(int groupId, MultiDocumentGroup multiDocumentGroup = null)
        {
            var configurationItems = GetRepository<ConfigurationItem>()
                .Get(configurationItem => configurationItem.Group.Id == groupId);

            if (multiDocumentGroup != null)
            {
                var existingConfigurationItems = multiDocumentGroup.ChangeProposals.Select(cp => cp.ConfigurationItem).ToList();
                configurationItems = configurationItems.Except(existingConfigurationItems);
            }

            var configurationItemsList = new SelectList(
                configurationItems.OrderBy(configurationItem => configurationItem.Name),
                "Id", "Name");
            return configurationItemsList;
        }

        /// <summary>
        /// Gets a SelectList of existing multi link numbers ordered by number.
        /// </summary>
        /// <returns>SelectList of existing ML numbers ordered by number.</returns>
        private SelectList GetExistingMultiLinkNumbersSelectList()
        {
            var existingMlList = new SelectList(GetRepository<MultiDocumentGroup>().Get()
                .OrderByDescending(multiDocumentGroup => multiDocumentGroup.Number), "Id", "Number");
            return existingMlList;
        }

        /// <summary>
        /// Populates the NewWorkingInformationPaperViewModel with data needed by the view.
        /// </summary>
        /// <param name="groupId">The ID of the group the view is for.</param>
        /// <param name="documentType">The type of document the model is for.</param>
        /// <returns>View model with data populated.</returns>
        private NewCapabilityTeamDocumentViewModel PopulateNewWorkingInformationPaperViewModel(int groupId, PaperDocumentType documentType)
        {
            var model = new NewCapabilityTeamDocumentViewModel
            {
                GroupId = groupId
            };

            return PopulateNewWorkingInformationPaperViewModel(model, documentType);
        }

        /// <summary>
        /// Populates the NewWorkingPaperViewModel with data needed by the view.
        /// </summary>
        /// <param name="model">Existing view model to populate.</param>
        /// <param name="documentType">The type of document the model is for.</param>
        /// <returns>View model with data populated.</returns>
        private NewCapabilityTeamDocumentViewModel PopulateNewWorkingInformationPaperViewModel
            (NewCapabilityTeamDocumentViewModel model, PaperDocumentType documentType)
        {
            var group = GetRepository<CapabilityTeam>().Get(model.GroupId);

            var currentUser = m_currentUser.CmsUser;

            var currentMeeting = group.CurrentMeeting;

            var numberGenerator = new PaperNumberGenerator(m_unitOfWork);
            numberGenerator.SetPaperType(documentType)
                .SetOriginator(currentUser.GetParticipatingEntity())
                .SetMeeting(currentMeeting);

            var populatedModel = new NewCapabilityTeamDocumentViewModel
            {
                GroupId = group.Id,
                GroupName = group.Name,
                DocumentNumberPrefix = string.Format("{0}-", numberGenerator.GetNumber())
            };

            PopulateNewDocumentViewModelProperties(populatedModel);

            return populatedModel;
        }

        /// <summary>
        /// Populates the properties used by all the document
        /// </summary>
        /// <param name="documentViewModel"></param>
        private void PopulateNewDocumentViewModelProperties(NewDocumentViewModel documentViewModel)
        {
            var releasabilityHelper = new ReleasabilityHelper(m_currentUser, GetRepository<Releasability>());
            var releasabilityMembersHelper = new ReleasabilityMembersHelper(GetRepository<Community>(), GetRepository<Nation>());
            var originatorsChoiceViewModelModal = new ReleasabilityMembersViewModelModal()
            {
                Members = releasabilityMembersHelper.PopulateCommunityNations(new ReleasabilityMembersViewModel(), GetRepository<Community>().GetNatoCommunity(), m_currentUser.Nationality)
            };

            documentViewModel.Classifications = GetClassificationsSelectList();
            documentViewModel.Releasabilities = releasabilityHelper.GetReleasabilitiesSelectList();
            documentViewModel.OriginatorsChoiceReleasability = GetRepository<Releasability>().GetOriginatorsChoice();
            documentViewModel.OriginatorsChoice = originatorsChoiceViewModelModal;
        }

        /// <summary>
        /// Gets a SelectList of classifications ordered by name.
        /// </summary>
        /// <returns>SelectList of classifications ordered by name.</returns>
        private SelectList GetClassificationsSelectList()
        {
            var classificationsList = new SelectList(GetRepository<Classification>().Get()
                .OrderBy(classification => classification.Name), "Id", "Name");
            return classificationsList;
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