using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.App.Web.Models;
using Nato.Cms.App.Web.Models.Releasabilities;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Repositories.Extensions;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Models.Domain;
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
        public DocumentGenerationController(ILogger logger, UnitOfWork unitOfWork,INotificationService notificationService, IMembershipService membershipService,
            IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService)
        {           
            m_documentsService= new DocumentsService(unitOfWork,notificationService,logger);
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
        public JsonResult GetSupportedDocumentTypesForGroup(int id)
        {
            var group = GetRepository<Group>().Get(id);

            var documentTypes = GetRepository<DocumentType>().Get(type =>
                type.IsDeprecated == false
                && type.CanCreate
                && type.GroupTypeSubmissibleTo == group.GroupType)
                .OrderBy(type=>type.Name)
                .Select(type =>new {typeName = type.Name,id=type.Id});
                                       
            return Json(documentTypes);
        }


        /// <summary>
        /// Gets a view to create a new working paper document.
        /// </summary>
        /// <param name="id">The database ID of the group the working paper is for.</param>
        /// <returns>View containing a form to generate a new working paper.</returns>
        [HttpGet]
        [RequireUserInGroup("id")]
        [GroupSideBar("id")]
        public PartialViewResult NewWorkingPaper(int id)
        {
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
        [RequireUserInGroup("GroupId")]
        [GroupSideBar("GroupId")]
        public ActionResult NewWorkingPaper(NewWorkingInformationPaperViewModel model)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                var sharePointFactory = new SharePointContextFactory(this.GetSharePointCookie(), Logger);

                var currentUser = GetCurrentUser().CmsUser;
                var group = GetRepository<Group>().Get(model.GroupId);
                var currentMeeting = GetRepository<Meeting>().GetCurrentMeetingForGroup(group);

                if (model.ReleasabilityId == GetRepository<Releasability>().GetOriginatorsChoice().Id)
                {
                    var releasabilityMembersHelper = new ReleasabilityMembersHelper(GetRepository<Community>(),
                        GetRepository<Nation>());
                    var generatedOriginatorsChoiceReleasability = releasabilityMembersHelper
                        .ReleasabilityMembersViewModelToOriginatorsChoiceReleasability(model.OriginatorsChoice.Members);
                    GetRepository<Releasability>().Save(generatedOriginatorsChoiceReleasability);
                    model.ReleasabilityId = generatedOriginatorsChoiceReleasability.Id;
                }
                else if (model.ReleasabilityId == null)
                {
                    model.ReleasabilityId = GetRepository<Releasability>().Get(releasabilty => releasabilty.Name == "None").First().Id;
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

        [RequireUserInGroup("ConfigurationItemId", GroupIdSource.ConfigurationItemId)]
        public JsonResult GetNewChangeProposalNumber(ChangeProposalJsonDocumentNumberRequest request)
        {           
            var result = new JsonContainer();

            var currentUser = GetCurrentUser().CmsUser;
            var configurationItem = GetRepository<ConfigurationItem>().Get(request.ConfigurationItemId);
            var currentMeeting = GetRepository<Meeting>().GetCurrentMeetingForGroup(configurationItem.Group);

            var existingMultiDocumentGroup = default(MultiDocumentGroup);
            if (request.MultiLinkId != null)
            {
                existingMultiDocumentGroup = GetRepository<MultiDocumentGroup>().Get((int)request.MultiLinkId);
            }
            
            var newCpNumber =  m_documentsService.NewChangeProposalNumber(
                request.Type, configurationItem, currentMeeting, currentUser.GetParticipatingEntity(), existingMultiDocumentGroup);

            newCpNumber = string.Format("{0}-R0",newCpNumber);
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
        [RequireUserInGroup("id")]
        [GroupSideBar("id")]
        public PartialViewResult NewInformationPaper(int id)
        {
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
        [RequireUserInGroup("GroupId")]
        [GroupSideBar("GroupId")]
        public ActionResult NewInformationPaper(NewWorkingInformationPaperViewModel model)
        {
            var result = default(ActionResult);

            if (ModelState.IsValid)
            {
                var sharePointFactory = new SharePointContextFactory(this.GetSharePointCookie(), Logger);

                var currentUser = GetCurrentUser().CmsUser;
                var group = GetRepository<Group>().Get(model.GroupId);
                var currentMeeting = GetRepository<Meeting>().GetCurrentMeetingForGroup(group);

                if (model.ReleasabilityId == GetRepository<Releasability>().GetOriginatorsChoice().Id)
                {
                    var releasabilityMembersHelper = new ReleasabilityMembersHelper(GetRepository<Community>(),
                        GetRepository<Nation>());
                    var generatedOriginatorsChoiceReleasability = releasabilityMembersHelper
                        .ReleasabilityMembersViewModelToOriginatorsChoiceReleasability(model.OriginatorsChoice.Members);
                    GetRepository<Releasability>().Save(generatedOriginatorsChoiceReleasability);
                    model.ReleasabilityId = generatedOriginatorsChoiceReleasability.Id;
                }
                else if (model.ReleasabilityId == null)
                {
                    model.ReleasabilityId = GetRepository<Releasability>().Get(releasabilty => releasabilty.Name == "None").First().Id;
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
        [RequireUserInGroup("id")]
        [GroupSideBar("id")]
        public PartialViewResult NewChangeProposal(int id)
        {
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
        //[RequireUserInGroup("id")]
        //[GroupSideBar("id")]
        [ValidateAntiForgeryToken]
        public ActionResult NewChangeProposal(NewChangeProposalViewModel model)
        {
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


                var currentMeeting = GetRepository<Meeting>().GetCurrentMeetingForGroup(configurationItem.Group);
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
                else if (model.ReleasabilityId == null)
                {
                    model.ReleasabilityId = GetRepository<Releasability>().Get(releasabilty => releasabilty.Name == "None").First().Id;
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
                    newDocumentId = m_documentsService.GenerateNewChangeProposal(changeProposalModel, sharePointFactory.GetSharePointContext());
                }
                else
                {
                    newDocumentId = m_documentsService.CreateNewChangeProposal(changeProposalModel);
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
            var group = GetRepository<Group>().Get(model.GroupId);

            var currentMeeting = GetRepository<Meeting>().GetCurrentMeetingForGroup(group);

            if (currentMeeting == null)
            {
                throw new NoCurrentMeetingException("There is no current meeting for the group.");
            }

            var releasabilityMembersHelper = new ReleasabilityMembersHelper(GetRepository<Community>(), GetRepository<Nation>());
            var originatorsChoiceViewModelModal = new ReleasabilityMembersViewModelModal()
            {
                Members = releasabilityMembersHelper.PopulateCommunityNations(new ReleasabilityMembersViewModel(), GetRepository<Community>().GetNatoCommunity(), GetCurrentUser().Nationality)
            };
            var populatedModel = new NewChangeProposalViewModel
            {
                Classifications = GetClassificationsSelectList(),
                Releasabilities = GetReleasabilitiesSelectList(),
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
        [RequireUserInGroup("id", GroupIdSource.ChangeProposalGroupId)]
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
        private NewWorkingInformationPaperViewModel PopulateNewWorkingInformationPaperViewModel(int groupId, PaperDocumentType documentType)
        {
            var model = new NewWorkingInformationPaperViewModel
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
        private NewWorkingInformationPaperViewModel PopulateNewWorkingInformationPaperViewModel
            (NewWorkingInformationPaperViewModel model, PaperDocumentType documentType)
        {
            var group = GetRepository<Group>().Get(model.GroupId);

            var currentUser = GetCurrentUser().CmsUser;

            var currentMeeting = GetRepository<Meeting>().GetCurrentMeetingForGroup(group);

            if (currentMeeting == null)
            {
                throw new NoCurrentMeetingException("There is no current meeting for the group.");
            }

            var releasabilityMembersHelper = new ReleasabilityMembersHelper(GetRepository<Community>(), GetRepository<Nation>());
            var originatorsChoiceViewModelModal = new ReleasabilityMembersViewModelModal()
            {
                Members = releasabilityMembersHelper.PopulateCommunityNations(new ReleasabilityMembersViewModel(), GetRepository<Community>().GetNatoCommunity(), GetCurrentUser().Nationality)
            };
            var populatedModel = new NewWorkingInformationPaperViewModel
            {
                Classifications = GetClassificationsSelectList(),
                Releasabilities = GetReleasabilitiesSelectList(),
                OriginatorsChoiceReleasability = GetRepository<Releasability>().GetOriginatorsChoice(),
                OriginatorsChoice = originatorsChoiceViewModelModal,
                GroupId = group.Id,
                GroupName = group.Name,
                DocumentNumberPrefix = string.Format("{0}-", m_documentsService.NextWorkingInformationPaperNumber(documentType, currentMeeting,currentUser.GetParticipatingEntity()))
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
        /// Gets a SelectList of releasabilities ordered by name.
        /// </summary>
        /// <returns>SelectList of releasabilities ordered by name.</returns>
        private SelectList GetReleasabilitiesSelectList()
        {
            var releasabilitiesList = new SelectList(GetReleasabilitiesChoicesForCurrentUser(), "Id", "Name");
            return releasabilitiesList;
        }

        /// <summary>
        /// Gets a list of releasabilities that the current user can choose from when creating a document.
        /// </summary>
        /// <returns>List of releasabilities the user can choose.</returns>
        private IEnumerable<Releasability> GetReleasabilitiesChoicesForCurrentUser()
        {
            var choices = GetRepository<Releasability>().GetDisplayableReleasabilities()
                .Where(releasability =>
                    releasability.Name != "None" //Exclude none from select list. Blank option represents none.
                    && (GetCurrentUser().Nationality.IsInReleasability(releasability) ||
                        releasability.Id == GetRepository<Releasability>().GetOriginatorsChoice().Id))
                .OrderBy(releasability => releasability.Name);

            return choices;
        }
      
        /// <summary>
        /// Gets a JSON object of configuration item editions for the passed configuration item.
        /// </summary>
        /// <param name="configurationItemId">The database ID of the configuration item the editions belong to.</param>
        /// <returns>JSON object with results stored in the Values parameter.</returns>
        [HttpPost]
        [ValidateAjaxAntiForgeryToken]
        [RequireUserInGroup("configurationItemId", GroupIdSource.ConfigurationItemId)]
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

        
        
        
        
        
        
        /// <summary>
        /// create new commment sheet
        /// </summary>
        /// <param name="docId"></param>
        /// <returns></returns>
        public ActionResult NewCommentSheet(int docId)
        {
            //User user = _repositoryFacade.UserRepository.Get()
            //    .First(u => u.Equals(SystemUser.GetCurrentUser(_membershipService, _profileService, _repositoryFacade.UserRepository, _repositoryFacade.AccountRepository).CmsUser));

            //Revision mainDoc = _repositoryFacade.RevisionRepository.Get(docId);
            //DocumentType docType = _repositoryFacade.DocumentTypeRepository.Get().First(dt => dt.Abbreviation.Equals("C"));
            //Meeting meeting = GetCurrentMeeting(mainDoc.Meeting.Group);
            //string nation = user.Nationality.Abbreviation;
            //List<ConfigurationItem> configItems = _repositoryFacade.ConfigItemRepository.Get().ToList();
            //List<Classification> classifications = _repositoryFacade.ClassificationRepository.Get().ToList();
            //List<Releasability> releasabilities = _repositoryFacade.ReleasabilityRepository.Get().ToList();

            //var file = new File(mainDoc.Title, docType.FileType, user);

            //DocumentGenerationViewModel model = new DocumentGenerationViewModel
            //{
            //    Classifications = classifications,
            //    Classification = classifications.First(),
            //    Items = configItems,
            //    Item = configItems.First(),
            //    Nation = nation,
            //    Meeting = meeting,
            //    DocumentLink = new List<Revision> { mainDoc },
            //    Dnco = docType.DocNumberOrder.OrderList,
            //    Releasabilities = releasabilities,
            //    Releasability = releasabilities.First(),
            //    Document = new Revision(mainDoc.Title,0, meeting, classifications.First(), releasabilities.First(),file)
            //    {
            //        Document = new Document(docType.Id,user.Nationality.Id)
            //    },
            //    DocType = docType,
            //    Group = mainDoc.Meeting.Group,
            //    Title = mainDoc.Title,
            //};

            //if (Session["model"] != null)
            //    Session["model"] = model;
            //else
            //    Session.Add("model", model);

            //return View("NewDocument", model);
            throw new NotImplementedException();
        }

        public ActionResult NewDocumentPartial(NewDocumentPartialViewModel model)
        {
            var result = default(ActionResult);

            var documentType = GetRepository<DocumentType>().Get(model.DocumentTypeId);

            switch (documentType.Name)
            {
                case "Working Paper":
                    result = NewWorkingPaper(model.GroupId);
                    break;
                case "Information Paper":
                    result = NewInformationPaper(model.GroupId);
                    break;
                case "Change Proposal":
                    result = NewChangeProposal(model.GroupId);
                    break;
            }

            return result;
        }
    }
}