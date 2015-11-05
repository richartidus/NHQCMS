using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.NewDocument;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Models.Domain.Exceptions;
using Nato.Cms.SharePoint;

namespace Nato.Cms.App.Web.Controllers
{
    /// <summary>
    /// Controller with actions to generate new documents.
    /// </summary>
    public class DocumentGenerationController : CmsController
    {

        private readonly DocumentsService m_documentsService;

        /// <summary>
        /// Creates a new DocumentGenerationController.
        /// </summary>
        /// <param name="unitOfWork">UnitOfWork to use for accessing database data.</param>
        /// <param name="notificationService">Notification service this controller will use</param>
        /// <param name="membershipService">Service to use for accessing ASP.NET Membership information.</param>
        /// <param name="profileService">Service to use for accessing ASP.NET Profile information.</param>
        /// <param name="logger">Logger to write event messages to.</param>
        public DocumentGenerationController(ILogger logger, UnitOfWork unitOfWork, INotificationService notificationService, IMembershipService membershipService,
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {
            m_documentsService = new DocumentsService(unitOfWork, notificationService, logger);
        }

        /// <summary>
        /// Index for document generation, gets user to select the group they wish to generate a document for
        /// </summary>
        /// <returns></returns>
        public ActionResult Index()
        {
            var currentUser = GetCurrentUser();
            var activeGroups = currentUser.GetActiveGroups().OrderBy(group => group.Name);

            var releasabilityMembersHelper = new ReleasabilityMembersHelper(GetRepository<Community>(), GetRepository<Nation>());
            var model = new DocumentGenerationIndexViewModel()
            {
                AvailableGroups = activeGroups,
                ReleasabilityMembersViewModel = releasabilityMembersHelper.PopulateCommunityNations(new ReleasabilityMembersViewModel(), GetRepository<Community>().GetNatoCommunity(), GetCurrentUser().Nationality)
            };

            return View("Index", model);
        }

        /// <summary>
        /// Document types supported by the group matching the supplied id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [RequireUserInGroup("id")]
        public JsonResult GetSupportedDocumentTypesForGroup(int id)
        {
            var group = GetRepository<Group>().Get(id);
            var supportedTypes = new List<DocumentType>();

            if (CurrentUserNatoHqStaff())
            {
                supportedTypes.AddRange(GetImsDocumentTypes());
            }

            supportedTypes.AddRange(GetDocumentTypesSupportedByGroup(group));

            var supportedTypesPropertiesToReturn = supportedTypes
                .Select(type => new { typeName = type.Name, id = type.Id });

            return Json(supportedTypesPropertiesToReturn);
        }

        /// <summary>
        /// Determines whether the current user is from NATO HQ Staff
        /// </summary>
        /// <returns></returns>
        private bool CurrentUserNatoHqStaff()
        {
            return GetCurrentUser().ParticipatingEntity is SupportStaff;
        }

        /// <summary>
        /// Gets the Ims document types from the database
        /// </summary>
        /// <returns></returns>
        private IEnumerable<DocumentType> GetImsDocumentTypes()
        {
            var repository = GetRepository<ImsDocumentType>();
            return repository.Get(type => type.CanCreate && !type.Archived && !type.IsDeprecated);
        }

        /// <summary>
        /// Gets the document types supported by the supplied group
        /// </summary>
        /// <param name="group"></param>
        /// <returns></returns>
        private IOrderedEnumerable<DocumentType> GetDocumentTypesSupportedByGroup(Group group)
        {
            return GetRepository<DocumentType>().Get(type =>
                type.IsDeprecated == false
                && type.CanCreate
                && type.GroupTypeSubmissibleTo == @group.GroupType)
                .OrderBy(type => type.Name);
        }

        /// <summary>
        /// Gets a view to create a new working paper document.
        /// </summary>
        /// <param name="id">The database ID of the group the working paper is for.</param>
        /// <returns>View containing a form to generate a new working paper.</returns>
        [HttpGet]
        public PartialViewResult NewWorkingPaper(int id)
        {
            var targetGroup = GetRepository<Group>().Get(id);
            RequireCurrentUserHasGroupPermission(targetGroup, Permission.DocumentsCreateDraftDocuments);

            var result = default(PartialViewResult);

            try
            {
                var model = PopulateNewWorkingInformationPaperViewModel(id, GetRepository<PaperDocumentType>().GetWorkingPaperType());
                result = PartialView("_NewWorkingPaperPartial", model);
            }
            catch (NoCurrentMeetingException)
            {
                var error = new ErrorAlertView
                {
                    Title = "No Current Meeting",
                    Message = "There is no active meeting for the selected group."
                };
                result = error.ErrorPartialViewResult;
            }

            return result;
        }

        /// <summary>
        /// Handles a request to create a new working paper document.
        /// </summary>
        /// <param name="model">Data to use to create the document.</param>
        /// <returns>FileStream containing the generated document or a view on error.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewWorkingPaper(NewCapabilityTeamDocumentViewModel model)
        {
            var targetGroup = GetRepository<Group>().Get(model.GroupId);
            RequireCurrentUserHasGroupPermission(targetGroup, Permission.DocumentsCreateDraftDocuments);

            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                var sharePointFactory = new SharePointContextFactory(this.GetSharePointCookie(), Logger);

                var currentUser = GetCurrentUser().CmsUser;
                var group = GetRepository<CapabilityTeam>().Get(model.GroupId);
                var currentMeeting = group.CurrentMeeting;

                if (model.ReleasabilityId == GetRepository<Releasability>().GetOriginatorsChoice().Id)
                {
                    var releasabilityMembersHelper = new ReleasabilityMembersHelper(GetRepository<Community>(),
                        GetRepository<Nation>());
                    var generatedOriginatorsChoiceReleasability = releasabilityMembersHelper
                        .ReleasabilityMembersViewModelToOriginatorsChoiceReleasability(model.OriginatorsChoice.Members);
                    GetRepository<Releasability>().Save(generatedOriginatorsChoiceReleasability);
                    model.ReleasabilityId = generatedOriginatorsChoiceReleasability.Id;
                }

                var workingPaperModel = new DocumentModel
                {
                    Classification = GetRepository<Classification>().Get(model.ClassificationId),
                    Releasability = GetRepository<Releasability>().Get((int)model.ReleasabilityId),
                    Author = currentUser,
                    Meeting = currentMeeting,
                    Title = model.Title
                };

                var newDocumentId = default(int);
                if (model.CreateTemplate)
                {
                    newDocumentId = m_documentsService.GenerateNewWorkingPaper(workingPaperModel, sharePointFactory.GetSharePointContext());
                }
                else
                {
                    newDocumentId = m_documentsService.CreateNewWorkingPaper(workingPaperModel);
                }

                result = RedirectToAction("Document", "Documents", new { id = newDocumentId });
            }
            else
            {
                result = View("_NewWorkingPaperPartial", PopulateNewWorkingInformationPaperViewModel(model, GetRepository<PaperDocumentType>().GetWorkingPaperType()));
            }

            return result;
        }

        [RequireGroupPermission(Permission.ChangeProposalCreate, "ConfigurationItemId", GroupIdSource.ConfigurationItemId)]
        public JsonResult GetNewChangeProposalNumber(ChangeProposalJsonDocumentNumberRequest request)
        {
            var result = new JsonContainer();

            var currentUser = GetCurrentUser().CmsUser;
            var configurationItem = GetRepository<ConfigurationItem>().Get(request.ConfigurationItemId);
            var currentMeeting = configurationItem.Group.CurrentMeeting;

            var existingMultiDocumentGroup = default(MultiDocumentGroup);
            if (request.MultiLinkId != null)
            {
                existingMultiDocumentGroup = GetRepository<MultiDocumentGroup>().Get((int)request.MultiLinkId);
            }

            var documentNumberGenerator = new ChangeProposalNumberGenerator(UnitOfWork)
                .SetChangeProposalType(request.Type)
                .SetConfigurationItem(configurationItem)
                .SetMeeting(currentMeeting)
                .SetOriginator(currentUser.GetParticipatingEntity())
                .SetMultiDocumentGroup(existingMultiDocumentGroup);

            var newCpNumber = documentNumberGenerator.GetNumber();

            newCpNumber = string.Format("{0}-R0", newCpNumber);
            result.Success = true;
            result.Values = newCpNumber;

            return Json(result);
        }

        /// <summary>
        /// Gets a view to create a new information paper document.
        /// </summary>
        /// <param name="id">The database ID of the group the information paper is for.</param>
        /// <returns>View containing a form to generate a new information paper.</returns>
        [HttpGet]
        public PartialViewResult NewInformationPaper(int id)
        {
            var targetGroup = GetRepository<Group>().Get(id);
            RequireCurrentUserHasGroupPermission(targetGroup, Permission.DocumentsCreateDraftDocuments);

            var result = default(PartialViewResult);

            try
            {
                var model = PopulateNewWorkingInformationPaperViewModel(id, GetRepository<PaperDocumentType>().GetInformationPaperType());
                result = PartialView("_NewInformationPaperPartial", model);
            }
            catch (NoCurrentMeetingException)
            {
                var error = new ErrorAlertView
                {
                    Title = "No Current Meeting",
                    Message = "There is no active meeting for the selected group."
                };
                result = error.ErrorPartialViewResult;
            }

            return result;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NewInformationPaper(NewCapabilityTeamDocumentViewModel model)
        {
            var targetGroup = GetRepository<Group>().Get(model.GroupId);
            RequireCurrentUserHasGroupPermission(targetGroup, Permission.DocumentsCreateDraftDocuments);

            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                var sharePointFactory = new SharePointContextFactory(this.GetSharePointCookie(), Logger);

                var currentUser = GetCurrentUser().CmsUser;
                var group = GetRepository<CapabilityTeam>().Get(model.GroupId);
                var currentMeeting = group.CurrentMeeting;

                if (model.ReleasabilityId == GetRepository<Releasability>().GetOriginatorsChoice().Id)
                {
                    var releasabilityMembersHelper = new ReleasabilityMembersHelper(GetRepository<Community>(),
                        GetRepository<Nation>());
                    var generatedOriginatorsChoiceReleasability = releasabilityMembersHelper
                        .ReleasabilityMembersViewModelToOriginatorsChoiceReleasability(model.OriginatorsChoice.Members);
                    GetRepository<Releasability>().Save(generatedOriginatorsChoiceReleasability);
                    model.ReleasabilityId = generatedOriginatorsChoiceReleasability.Id;
                }

                var informationPaperModel = new DocumentModel
                {
                    Classification = GetRepository<Classification>().Get(model.ClassificationId),
                    Releasability = GetRepository<Releasability>().Get((int)model.ReleasabilityId),
                    Author = currentUser,
                    Meeting = currentMeeting,
                    Title = model.Title
                };

                var newDocumentId = default(int);
                if (model.CreateTemplate)
                {
                    newDocumentId = m_documentsService.GenerateNewInformationPaper(informationPaperModel, sharePointFactory.GetSharePointContext());
                }
                else
                {
                    newDocumentId = m_documentsService.CreateNewInformationPaper(informationPaperModel);
                }

                result = RedirectToAction("Document", "Documents", new { id = newDocumentId });
            }
            else
            {
                result = View("_NewWorkingPaperPartial", PopulateNewWorkingInformationPaperViewModel(model, GetRepository<PaperDocumentType>().GetInformationPaperType()));
            }

            return result;
        }

        /// <summary>
        /// Gets a view to create a new change proposal document.
        /// </summary>
        /// <param name="id">The database ID of the group the change proposal is for.</param>
        /// <returns>View containing a form to generate a new change proposal.</returns>
        [HttpGet]
        public PartialViewResult NewChangeProposal(int id)
        {
            var targetGroup = GetRepository<Group>().Get(id);
            RequireCurrentUserHasGroupPermission(targetGroup, Permission.ChangeProposalCreate);

            var result = default(PartialViewResult);

            try
            {
                var model = PopulateNewChangeProposalViewModel(id);
                result = PartialView("_NewChangeProposalPartial", model);
            }
            catch (NoCurrentMeetingException)
            {
                var error = new ErrorAlertView
                {
                    Title = "No Current Meeting",
                    Message = "There is no active meeting for the selected group."
                };
                result = error.ErrorPartialViewResult;
            }

            return result;
        }

        /// <summary>
        /// Gets a view to create a new change proposal document.
        /// </summary>
        /// <returns>View containing a form to generate a new change proposal.</returns>
        [HttpPost]
        [RequireGroupPermission(Permission.ChangeProposalCreate, "ConfigurationItemId", GroupIdSource.ConfigurationItemId)]
        [ValidateAntiForgeryToken]
        public ActionResult NewChangeProposal(NewChangeProposalViewModel model)
        {
            var targetConfigurationItem = GetRepository<ConfigurationItem>().Get(model.ConfigurationItemId);
            RequireCurrentUserHasGroupPermission(targetConfigurationItem.Group, Permission.ChangeProposalCreate);

            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                if (model.Type == null)
                {
                    throw new NullReferenceException("Type is required.");
                }

                var sharePointFactory = new SharePointContextFactory(this.GetSharePointCookie(), Logger);

                var currentUser = GetCurrentUser().CmsUser;
                var configurationItem = GetRepository<ConfigurationItem>().Get(model.ConfigurationItemId);

                var edition = default(ConfigurationItemEdition);

                if (model.ConfigurationItemEditionId != null)
                {
                    edition = GetRepository<ConfigurationItemEdition>().Get(model.ConfigurationItemEditionId.Value);
                }


                var currentMeeting = configurationItem.Group.CurrentMeeting;
                var existingMultiLink = default(MultiDocumentGroup);
                if (model.ExistingMultilinkId != null)
                {
                    existingMultiLink = GetRepository<MultiDocumentGroup>().Get((int)model.ExistingMultilinkId);
                }

                if (model.ReleasabilityId == GetRepository<Releasability>().GetOriginatorsChoice().Id)
                {
                    var releasabilityMembersHelper = new ReleasabilityMembersHelper(GetRepository<Community>(),
                        GetRepository<Nation>());
                    var generatedOriginatorsChoiceReleasability = releasabilityMembersHelper
                        .ReleasabilityMembersViewModelToOriginatorsChoiceReleasability(model.OriginatorsChoice.Members);
                    GetRepository<Releasability>().Save(generatedOriginatorsChoiceReleasability);
                    model.ReleasabilityId = generatedOriginatorsChoiceReleasability.Id;
                }

                var changeProposalModel = new ChangeProposalModel
                {
                    Classification = GetRepository<Classification>().Get(model.ClassificationId),
                    Releasability = GetRepository<Releasability>().Get((int)model.ReleasabilityId),
                    Meeting = currentMeeting,
                    Author = currentUser,
                    Title = model.Title,
                    ConfigurationItem = configurationItem,
                    CoordinatedImplementation = model.Cir,
                    MultiDocumentGroup = existingMultiLink,
                    ChangeProposalType = model.Type.Value,
                    TargetEdition = edition
                };


                var newDocumentId = default(int);
                if (model.CreateTemplate)
                {
                    newDocumentId = m_documentsService.GenerateNewChangeProposal(changeProposalModel, sharePointFactory.GetSharePointContext()).Id;
                }
                else
                {
                    newDocumentId = m_documentsService.GenerateChangeProposal(changeProposalModel).Id;
                }

                result = RedirectToAction("Document", "Documents", new { id = newDocumentId });
            }
            else
            {
                result = View("_NewChangeProposalPartial", PopulateNewChangeProposalViewModel(model));
            }

            return result;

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

            var currentMeeting = group.CurrentMeeting;

            if (currentMeeting == null)
            {
                throw new NoCurrentMeetingException("There is no current meeting for the group.");
            }

            var releasabilityHelper = new ReleasabilityHelper(GetCurrentUser(), GetRepository<Releasability>());
            var releasabilityMembersHelper = new ReleasabilityMembersHelper(GetRepository<Community>(), GetRepository<Nation>());
            var originatorsChoiceViewModelModal = new ReleasabilityMembersViewModelModal()
            {
                Members = releasabilityMembersHelper.PopulateCommunityNations(new ReleasabilityMembersViewModel(), GetRepository<Community>().GetNatoCommunity(), GetCurrentUser().Nationality)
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
        /// Gets a information about an existing Multi Document group.
        /// </summary>
        /// <param name="id">The database ID of the multi document group.</param>
        /// <returns>JSON container containing information about the multi document group.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireGroupPermission(Permission.ChangeProposalCreate, "id", GroupIdSource.ChangeProposalGroupId)]
        public JsonResult GetMultiDocumentGroupDetails(int id)
        {
            var multiDocumentGroup = GetRepository<MultiDocumentGroup>().Get(id);

            var latestTitle = multiDocumentGroup.LatestTitle;
            var existingConfigurationItems = multiDocumentGroup.ConfigurationItems
                .Select(configurationItem => configurationItem.Id);

            var jsonContainer = new JsonContainer
            {
                Success = true,
                Values = new { LatestTitle = latestTitle, ExistingConfigurationItems = existingConfigurationItems }
            };

            return Json(jsonContainer);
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

            var currentUser = GetCurrentUser().CmsUser;

            var currentMeeting = group.CurrentMeeting;

            var releasabilityHelper = new ReleasabilityHelper(GetCurrentUser(), GetRepository<Releasability>());
            var releasabilityMembersHelper = new ReleasabilityMembersHelper(GetRepository<Community>(), GetRepository<Nation>());
            var originatorsChoiceViewModelModal = new ReleasabilityMembersViewModelModal()
            {
                Members = releasabilityMembersHelper.PopulateCommunityNations(new ReleasabilityMembersViewModel(), GetRepository<Community>().GetNatoCommunity(), GetCurrentUser().Nationality)
            };

            var paperNumberGenerator = new PaperNumberGenerator(UnitOfWork);
            paperNumberGenerator.SetPaperType(documentType)
                .SetMeeting(currentMeeting)
                .SetOriginator(currentUser.GetParticipatingEntity());

            var populatedModel = new NewCapabilityTeamDocumentViewModel
            {
                Classifications = GetClassificationsSelectList(),
                Releasabilities = releasabilityHelper.GetReleasabilitiesSelectList(),
                OriginatorsChoiceReleasability = GetRepository<Releasability>().GetOriginatorsChoice(),
                OriginatorsChoice = originatorsChoiceViewModelModal,
                GroupId = group.Id,
                GroupName = group.Name,
                DocumentNumberPrefix = string.Format("{0}-", paperNumberGenerator.GetNumber())
            };

            return populatedModel;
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
        /// Gets a JSON object of configuration item editions for the passed configuration item.
        /// </summary>
        /// <param name="configurationItemId">The database ID of the configuration item the editions belong to.</param>
        /// <returns>JSON object with results stored in the Values parameter.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireGroupPermission(Permission.ChangeProposalCreate, "configurationItemId", GroupIdSource.ConfigurationItemId)]
        public JsonResult GetConfigurationItemEditions(int configurationItemId)
        {
            var jsonContainer = new JsonContainer
            {
                Success = true,
                Values = GetRepository<ConfigurationItemEdition>()
                    .Get(edition => edition.ConfigurationItem.Id == configurationItemId)
                    .Select(edition => new { edition.Id, edition.Name })
            };

            return Json(jsonContainer);
        }

        [RequireUserInGroup("GroupId")]
        public ActionResult NewDocumentPartial(NewDocumentPartialViewRequest request)
        {
            var result = default(ActionResult);

            var documentType = GetRepository<DocumentType>().Get(request.DocumentTypeId);

            switch (documentType.Name)
            {
                case "Working Paper":
                    result = NewWorkingPaper(request.GroupId);
                    break;
                case "Information Paper":
                    result = NewInformationPaper(request.GroupId);
                    break;
                case "Change Proposal":
                    result = NewChangeProposal(request.GroupId);
                    break;
            }

            return result;
        }
    }
}