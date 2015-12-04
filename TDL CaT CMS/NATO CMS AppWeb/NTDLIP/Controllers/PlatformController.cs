using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Nato.Cms.App.Web.Controllers;
using Nato.Cms.App.Web.Filters;
using Nato.Cms.App.Web.Filters.Authorization;
using Nato.Cms.App.Web.NTDLIP.Models;
using Nato.Cms.App.Web.Services;
using Nato.Cms.Data;
using Nato.Cms.Models.Domain;
using Nato.Cms.Models.Domain.NTDLIP;
using Nato.Cms.Common.Logging;
using Nato.Cms.Domain.Repositories;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.AspNet.ProfileService;
using Nato.Cms.Domain.Services.UserService;
using Nato.Cms.Models.Domain.Enums;
using Nato.Cms.Domain.Repositories.Extensions;

namespace Nato.Cms.App.Web.NTDLIP.Controllers
{
    /// <summary>
    /// Controller responsible NTDLIP main view
    /// </summary>
    [OutputCache(NoStore = true, Duration = 0, VaryByParam = "*")]
    public class PlatformController : CmsController
    {
        public PlatformController(ILogger logger, UnitOfWork unitOfWork, IMembershipService membershipService, IProfileService profileService)
            : base(logger, unitOfWork, membershipService, profileService) { }


        /// <summary>
        /// Index action for the controller
        /// </summary>
        /// <param name="groupId">Id of the group </param>
        /// <returns>Action result appropriate for the carried out action</returns>
        [RequireTdlCatPermission(Permission.NtdlipViewExport)]
        [TdlCatGroupSideBar]
        public ActionResult Index()
        {

            MainViewModel model = CreateMainViewModel();

            var platforms = GetRepository<Platform>().Get();
            model.TableModels = ConvertDomainModelsToIndexViewModels(platforms);

            return View("../../NTDLIP/Views/Platform/Index", model);
        }



        /// <summary>
        /// Converts list of platform domain models into view models for the index view
        /// </summary>
        /// <param name="platforms"></param>
        /// <returns></returns>
        private List<PlatformDisplayTableViewModel> ConvertDomainModelsToIndexViewModels(IEnumerable<Platform> platforms)
        {
            return platforms.Select(p =>
                new PlatformDisplayTableViewModel
                {
                    PlatformId = p.Id,
                    Nation = GetNationName(p),
                    Platform = p.Name,
                    Service = p.Service != null ? p.Service.Name : "",
                    Version = p.Version ?? "",
                    Role = p.Role != null ? p.Role.Name : "",
                    RetirementYear = p.RetirementDate.HasValue ? p.RetirementDate.Value.ToString("yyyy") : ""
                }).OrderBy(p => p.Nation).ToList();
        }


        private string GetNationName(Platform platform)
        {
            var name = default(string);
            if (platform.Owner != null)
            {
                if (DocumentOwnerIsNtdlipNATO(platform.Owner))
                {
                    name = "NATO";
                }
                else
                {
                    name = platform.Owner.Name;
                }
            }

            return name;
        }

        /// <summary>
        /// Post the details of the platform
        /// </summary>
        /// <param name="model">Platform model</param>
        /// <returns>Model with data</returns>
        [HttpPost]
        [TdlCatGroupSideBar]
        [RequireTdlCatPermission(Permission.NtdlipListManagement)]
        [ValidateAjaxAntiForgeryToken]
        public ActionResult Edit(PlatformDetailsViewModel model)
        {
            var returnView = default(ActionResult);
            var count = 0;
            if (model.DataLinks != null)
            {
                count = model.DataLinks.Count();
            }

            RemoveDateValidation(count);
            var platformRepo = GetRepository<Platform>();
            var dataLinksDomainModels = platformRepo.Get(model.ID).DataLinks;
            var dataLinkImplementationView = new List<DataLinkViewModel>();
            foreach (var dataLinkImp in dataLinksDomainModels)
            {
                var dataLinkViewModel = ConvertDataLinkToViewModel(dataLinkImp.DataLink, model.ID);
                dataLinkImplementationView.Add(dataLinkViewModel);
            }

            model.DataLinks = dataLinkImplementationView;
            model = AppendModelLists(model);
            if (ModelState.IsValid)
            {
                var domainModel = ConvertToDomainModel(model);
                platformRepo.Save(domainModel);
                model.FeedbackMessage = "Saved Succesfully.";
            }
            else
            {
            }
            returnView = PartialView("../../NTDLIP/Views/Shared/_PlatformEdit", model);
            return returnView;
        }


        /// <summary>
        /// Remove date validation, due to unwanted ids being placed within view
        /// </summary>
        /// <param name="implementationCount">Number of Data link implementations associated with dates</param>
        private void RemoveDateValidation(int implementationCount)
        {
            for (int i = 0; i < implementationCount; i++)
            {
                ModelState.Remove(string.Format("DataLinks[{0}].ImplementationDetail.StartDate", i));
                ModelState.Remove(string.Format("DataLinks[{0}].ImplementationDetail.EndDate", i));
            }
        }

        /// <summary>
        /// Return a view for adding a data link to the Platform model
        /// </summary>
        /// <param name="modelId">Model to add the data link to</param>
        /// <returns>View for the new data link</returns>
        [HttpGet]
        [RequireTdlCatPermission(Permission.NtdlipListManagement)]
        [TdlCatGroupSideBar]
        public ActionResult AddLink(int platformId)
        {
            var priorities = GetRepository<DataLinkImplementationPriority>().Get();
            var dataLinks = GetRepository<DataLink>().Get();
            var newDataLink = new DataLinkViewModel()
            {
                DataLinkName = "New Data Link",
                DataLinks = new SelectList(dataLinks, "Id", "Name"),
                ImplementationDetail = NewDataLinkImplementationViewModel(platformId, priorities)

            };
            ViewData["DataLinkMessage"] = "New Data Link Implementation";
            return View("../../NTDLIP/Views/Platform/EditDataLink", newDataLink);
        }

        /// <summary>
        /// Retrieve the confirmation page for deleting a data implementation link
        /// </summary>
        /// <param name="linkId">Data Link that the implementation belongs to</param>
        /// <param name="platformId">Platform that the implementation is made against</param>
        /// <returns>Confirmation page view for a data link implementation</returns>
        [RequireTdlCatPermission(Permission.NtdlipListManagement)]
        [TdlCatGroupSideBar()]
        [HttpGet]
        public ActionResult Delete(int linkId, int platformId)
        {
            var dataLink = GetRepository<DataLink>().Get(linkId);
            var implementations = GetRepository<DataLinkImplementationDetail>().Get()
                .Where(i => i.DataLinkId == dataLink.Id)
                .Where(i => i.PlatformId == platformId).ToList();
            var dataLinkViewModel = CreateDataLinkModels(implementations).First();
            return View("../../NTDLIP/Views/Platform/DeleteDataLink", dataLinkViewModel);
        }

        /// <summary>
        /// Delete a data link implementation
        /// </summary>
        /// <param name="model">Model containing the data link implementation id</param>
        /// <returns>View of Platform Details</returns>
        [RequireTdlCatPermission(Permission.NtdlipListManagement)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        [TdlCatGroupSideBar]
        public ActionResult DeleteLink(DataLinkViewModel model)
        {
            var result = default(ActionResult);
            var implementationRepo = GetRepository<DataLinkImplementationDetail>();
            var group = GetRepository<Group>().Get(3);
            var currentUser = GetCurrentUser();

            if (UserHasRoleInGroup(currentUser, group, Role.NatoHeadOfDelegation)
                || UserHasRoleInGroup(currentUser, group, Role.GroupManager))
            {
                implementationRepo.Delete(model.ImplementationDetail.Id);
                result = new RedirectResult(Url.Action("Index") + "#platformId=" + model.ImplementationDetail.PlatformID);
            }
            else
            {
                result = View("../../NTDLIP/Views/Platform/EditDataLink");
            }
            return result;
        }

        [TdlCatGroupSideBar]
        [HttpGet]
        [RequireTdlCatPermission(Permission.NtdlipListManagement)]
        public ActionResult EditLink(int linkId, int platformId)
        {
            var dataLinkRepo = GetRepository<DataLink>();
            var implementationRepo = GetRepository<DataLinkImplementationDetail>();
            var dataLink = dataLinkRepo.Get(linkId);

            var implementationDetails = implementationRepo.Get()
                .Where(i => i.DataLinkId == dataLink.Id)
                .Where(i => i.PlatformId == platformId).ToList();


            var dataLinkViewModel = CreateDataLinkModels(implementationDetails).First();
            ViewData["DataLinkMessage"] = "Edit Data Link Implementation";
            return View("../../NTDLIP/Views/Platform/EditDataLink", dataLinkViewModel);
        }

        /// <summary>
        /// Return the view for creating a new platform
        /// </summary>
        /// <returns>View for creating a new platform</returns>
        [HttpGet]
        [TdlCatGroupSideBar()]
        [RequireTdlCatPermission(Permission.NtdlipListManagement)]
        public ActionResult New()
        {
            var viewModel = NewPlatformDetailsViewModel();
            var user = GetCurrentUser();
            var nation = user.CmsUser.GetParticipatingEntity();

            if(DocumentOwnerIsNtdlipNATO(nation))
            {
                viewModel.Nation = "NATO";
            }
            else
            {
                viewModel.Nation = nation.Name;
            }
            viewModel.NationID = nation.Id;
            return View("../../NTDLIP/Views/Platform/Add", viewModel);

        }


        /// <summary>
        /// Save the model when creating a new platform
        /// </summary>
        /// <param name="model">Model to save to the database</param>
        /// <returns>View after saving</returns>
        [HttpPost]
        [TdlCatGroupSideBar]
        [RequireTdlCatPermission(Permission.NtdlipListManagement)]
        [ValidateAntiForgeryToken]
        public ActionResult New(PlatformDetailsViewModel model)
        {
            var returnView = default(ActionResult);
            var platformRepo = GetRepository<Platform>();
            if (ModelState.IsValid)
            {
                var domainModel = ConvertToDomainModel(model);
                platformRepo.Save(domainModel);
                returnView = RedirectToAction("Index");
            }
            else
            {
                model = AppendModelLists(model);
                returnView = View("../../NTDLIP/Views/Platform/Add", model);
            }
            return returnView;
        }

        /// <summary>
        /// Edit a Data Link Implementation
        /// </summary>
        /// <param name="model">Data Link View Model, containing the implementation model</param>
        /// <returns>Implementation </returns>
        [HttpPost]
        [RequireTdlCatPermission(Permission.NtdlipListManagement)]
        [TdlCatGroupSideBar()]
        [ValidateAntiForgeryToken]
        public ActionResult EditLink(DataLinkViewModel model)
        {
            var result = default(ActionResult);
            if (ModelState.IsValid)
            {
                var dataImplementationRepo = GetRepository<DataLinkImplementationDetail>();
                model.ImplementationDetail.DataLinkID = model.DataLinkID;
                var domainDataImplementationModel = ConvertDataLinkImplementationToDomain(model.ImplementationDetail);
                dataImplementationRepo.Save(domainDataImplementationModel);
                result = new RedirectResult(Url.Action("Index") + "#platformId=" + model.ImplementationDetail.PlatformID);
            }
            else
            {
                var dataLinks = GetRepository<DataLink>().Get();
                var priorities = GetRepository<DataLinkImplementationPriority>().Get();
                model.DataLinks = new SelectList(dataLinks, "Id", "Name");
                model.ImplementationDetail.Priorities = new SelectList(dataLinks, "Id", "Name");
                result = View("../../NTDLIP/Views/Platform/EditDataLink", model);
            }
            return result;

        }

        /// <summary>
        /// Append Select Lists to the view model, for use in the view
        /// </summary>
        /// <param name="model">Model to append lists to</param>
        /// <returns>Model with select lists appended.</returns>
        private PlatformDetailsViewModel AppendModelLists(PlatformDetailsViewModel model)
        {
            var services = GetRepository<Service>().Get();
            var roles = GetRepository<PlatformRole>().Get();
            model.Services = new SelectList(services, "Id", "Name");
            model.Roles = new SelectList(roles, "Id", "Name");
            return model;
        }

        /// <summary>
        /// Returns the view for platform details
        /// </summary>
        /// <param name="platformId">Platform ID to retrieve platform</param>
        /// <returns>Partial View or HTTP Not Found</returns>
        [HttpGet]
        [RequireTdlCatPermission(Permission.NtdlipViewExport)]
        [TdlCatGroupSideBar()]
        public ActionResult ViewDetails(int platformId)
        {
            ActionResult result;
            if (PlatformExists(platformId))
            {

                PlatformDetailsViewModel model = GetDetailsViewModel(platformId);

                if (CurrentUserHasGroupPermission(GetRepository<Group>().GetTdlCat(), Permission.NtdlipListManagement))
                {
                    result = PartialView("../../NTDLIP/Views/Shared/_PlatformEdit", model);
                }
                else
                {
                    result = PartialView("../../NTDLIP/Views/Shared/_PlatformDetailsView", model);
                }
            }
            else
            {
                result = HttpNotFound();
            }
            return result;

        }

        /// <summary>
        /// Return a boolean value as to whether the System User is a Head of Delegate
        /// Of a nation responsible for a platform
        /// </summary>
        /// <param name="platformId">Platform Id, linking to a platform.</param>
        /// <returns>Boolean value as to whether the System User is a Head of Delegate for the provided platform</returns>
        private bool IsHodOfPlatformNation(int platformId)
        {
            const string tdlName = "TDL CaT";
            var platformRepo = GetRepository<Platform>();
            var groupRepo = GetRepository<Group>();

            var platform = platformRepo.Get(platformId);
            var tdlGroup = groupRepo.Get(m => m.Name == tdlName).FirstOrDefault();

            var user = GetCurrentUser();
            var platformNation = GetPlatformOwner(platform);

            return UserHasRoleInGroup(user, tdlGroup, Role.NatoHeadOfDelegation) && IsOfNationality(user, platformNation);

        }

        /// <summary>
        /// Return a boolean value as to whether the System user is of the same nationality as a Document Owner
        /// </summary>
        /// <param name="user">System user to check for nationality for</param>
        /// <param name="owner">Document Owner to check for nationality for</param>
        /// <returns>Boolean value as to whether the System user is of the same nationality as the provided Document Owner</returns>
        private bool IsOfNationality(SystemUser user, DocumentOwner owner)
        {
            var userNationality = user.Nationality.Abbreviation;
            var ownerNaitionality = owner.Abbreviation;
            return userNationality == ownerNaitionality;
        }

        /// <summary>
        /// Return a boolean value as to whether the System User is a Head of Delegation within a certain group
        /// </summary>
        /// <param name="user">System User to check for role</param>
        /// <param name="group">Group to check for role in</param>
        /// <returns>Boolean value as to whehter the System User is a Head of Delegatation within the provided group</returns>
        private bool UserHasRoleInGroup(SystemUser user, Group group, Role role)
        {
            var userRole = user.GetRoleInGroup(group);
            return userRole == role;
        }

        /// <summary>
        /// Retrieve the nation to whom the platform belongs to
        /// </summary>
        /// <param name="platform">Platform to find owner for</param>
        /// <returns>Document Owner for the platform</returns>
        private DocumentOwner GetPlatformOwner(Platform platform)
        {
            var ownerId = platform.OwnerId;
            var documentOwnerRepo = GetRepository<DocumentOwner>();
            var documentOwner = documentOwnerRepo.Get(ownerId);
            return documentOwner;
        }

        /// <summary>
        /// Returns action 
        /// </summary>
        /// <param name="model"></param>
        /// <param name="groupId"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequireTdlCatPermission(Permission.NtdlipViewExport)]
        [TdlCatGroupSideBar()]
        public ActionResult Index(SearchBarViewModel model, int groupId)
        {
            MainViewModel mainModel = CreateMainViewModel(model);


            var platforms = PlatformsMatchingSearchCriteria(model);

            mainModel.TableModels = ConvertDomainModelsToIndexViewModels(platforms);

            return View("../../NTDLIP/Views/Platform/Index", mainModel);
        }


        /// <summary>
        /// Creates the main model used in the view model
        /// </summary>
        /// <param name="searchBarModel">Search bar model</param>
        /// <returns>Created main view model</returns>
        private MainViewModel CreateMainViewModel()
        {
            return CreateMainViewModel(new SearchBarViewModel());
        }

        /// <summary>
        /// Creates the main model used in the view model
        /// </summary>
        /// <param name="searchBarModel">Search bar model</param>
        /// <returns>Created main view model</returns>
        private MainViewModel CreateMainViewModel(SearchBarViewModel searchBarModel)
        {
            AddSelectListDataToSearchModel(searchBarModel);
            MainViewModel mainModel = new MainViewModel()
            {
                SearchModel = searchBarModel,
                CanManageLists = CurrentUserHasGroupPermission(GetRepository<Group>().GetTdlCat(), Permission.NtdlipListManagement)
            };
            return mainModel;
        }

        /// <summary>
        /// Return boolean value indicating whether a platform exists
        /// </summary>
        /// <param name="platformId">platform id to check the platform for</param>
        /// <returns>Boolean value indicating whether a platform exists</returns>
        private bool PlatformExists(int platformId)
        {
            try
            {
                var platform = GetRepository<Platform>().Get(platformId);
                return platform != null;
            }
            catch (EntityNotFoundException)
            {
                return false;
            }
        }

        /// <summary>
        /// Create a new Platform Details model for use in the Details View
        /// </summary>
        /// <param name="platformID">Id of the platform to retrieve</param>
        /// <returns>new PlatformDetails Model</returns>
        private PlatformDetailsViewModel GetDetailsViewModel(int platformID)
        {

            var platform = GetRepository<Platform>().Get(platformID);

            var model = new PlatformDetailsViewModel()
            {
                ID = platform.Id,
                Name = platform.Name,
                NationID = platform.Owner.Id,
                Nation = GetNationName(platform),
                Version = platform.Version,
                Service = platform.Service.Name,
                ServiceID = platform.ServiceId,
                RoleID = platform.Role == null ? 0 : platform.Role.Id,
                RoleName = platform.Role == null ? "" : platform.Role.Name,
                DataLinks = CreateDataLinkModels(platform.DataLinks),
                Comment = platform.Comment,
                RetirementYear = (platform.RetirementDate == null) ? default(int) : platform.RetirementDate.Value.Year,
                SourceReleaseDate = platform.SourceReleaseDate.Year
            };

            model = AppendModelLists(model);

            return model;
        }



        /// <summary>
        /// Return JSON object of a Data Link object
        /// </summary>
        /// <param name="platformId">Platform to link Data Link object to</param>
        /// <param name="dataLinkId">Data Link object to find</param>
        /// <returns>JSON object containing the Data Link object</returns>
        [RequireTdlCatPermission(Permission.NtdlipViewExport)]
        public JsonResult GetModelDataLink(int platformId, int dataLinkId)
        {
            var platform = GetRepository<Platform>().Get(platformId);
            var dataLink = platform.DataLinks.Where(dl => dl.DataLinkId == dataLinkId).First();
            return Json(new
            {
                ID = dataLink.Id,
                Name = dataLink.DataLink.Name,
                Priority = dataLink.DataLinkImplementationPriority.Name,
                StartYear = dataLink.StartDate.Year.ToString(),
                EndYear = dataLink.EndDate.Year.ToString(),
            }, JsonRequestBehavior.AllowGet);

        }

        /// <summary>
        /// Create a list of DataLinkViewModels
        /// </summary>
        /// <param name="dataLinkImplementations">Data links to implement into models</param>
        /// <returns></returns>
        private IEnumerable<DataLinkViewModel> CreateDataLinkModels(ICollection<DataLinkImplementationDetail> dataLinkImplementations)
        {
            var dataLinks = GetRepository<DataLink>().Get();
            var priorities = GetRepository<DataLinkImplementationPriority>().Get();
            ICollection<DataLinkViewModel> dataLinkModels = new List<DataLinkViewModel>();
            foreach (var implementation in dataLinkImplementations)
            {
                dataLinkModels.Add(new DataLinkViewModel()
                    {
                        DataLinkID = implementation.DataLinkId,
                        PlatformId = dataLinkImplementations.First().PlatformId,
                        DataLinkName = implementation.DataLink.Name,
                        DataLinks = new SelectList(dataLinks, "Id", "Name"),
                        ImplementationDetail = new DataLinkImplementationViewModel()
                        {
                            Priority = implementation.DataLinkImplementationPriority.Name,
                            EndDate = implementation.EndDate.Year,
                            StartDate = implementation.StartDate.Year,
                            PlatformID = implementation.PlatformId,
                            DataLinkID = implementation.DataLinkId,
                            PriorityID = implementation.PriorityId,
                            Priorities = new SelectList(priorities, "Id", "Name"),
                            Id = implementation.Id

                        }
                    });
            }

            return dataLinkModels;
        }


        /// <summary>
        /// filter the platforms by filter parameters provided by the ViewModel
        /// </summary>
        /// <param name="platforms"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private IEnumerable<Platform> PlatformsMatchingSearchCriteria(SearchBarViewModel model)
        {
            var searchCriteria = BuildSearchCriteria(model);

            IEnumerable<Platform> platforms = default(IEnumerable<Platform>);

            if (searchCriteria == default(Specification<Platform>))
            {
                platforms = GetRepository<Platform>().Get();
            }
            else
            {
                platforms = GetRepository<Platform>().Get(searchCriteria.Predicate);
            }
            return platforms;
        }

        /// <summary>
        /// Add nation parameters within the search query. If the user has selected 'NATO', allow multiple ids of the NATO document owners.
        /// </summary>
        /// <param name="nationId">Id of the nation that has been selected as a search criteria</param>
        /// <param name="builder">The builder being used to construct the query.</param>
        private void AddNationCriteria(int nationId, SpecificationBuilder<Platform> builder)
        {
            if (nationId == 0) //If the user has selected NATO
            {
                var repo = GetRepository<DocumentOwner>();
                var dataLinkSupportStaff = repo.GetDataLinkSupportStaffOwner();
                var actOwner = repo.GetACTStaffOwner();
                var acoOwner = repo.GetACOStaffOwner();
                builder.AddAnd(m => m.Owner.Id == dataLinkSupportStaff.Id ||
                    m.Owner.Id == acoOwner.Id ||
                    m.Owner.Id == actOwner.Id);
            }
            else
            {
                builder.AddAnd(p => p.Owner.Id == nationId);
            }
        }

        private Specification<Platform> BuildSearchCriteria(SearchBarViewModel model)
        {
            var searchCriteriaBuilder = new SpecificationBuilder<Platform>();
            if (model.NationId != null)
            {
                AddNationCriteria(model.NationId.Value, searchCriteriaBuilder);
            }
            if (model.SearchText != null)
            {
                //TODO determine why the embedded specification predicates do not work with EF. 
                var searchTextLowered = model.SearchText.ToLower();

                searchCriteriaBuilder.AddAnd(p =>
                    p.Role.Name.ToLower().Contains(searchTextLowered) ||
                    p.Version.ToLower().Contains(searchTextLowered) ||
                    p.Name.ToLower().Contains(searchTextLowered) ||
                    p.Comment.ToLower().Contains(searchTextLowered)

                    );
            }
            if (model.DataLinkServiceFrom != null)
            {
                var dataLinkServiceFrom = new DateTime(model.DataLinkServiceFrom.Value, 1, 1);

                //TODO Research need for this embedded IF.  Currently required as otherwise search returns platforms because other Data Links they implement
                if (model.DataLinkId == null)
                {
                    searchCriteriaBuilder.AddAnd(
                        p => p.DataLinks.Count(implementation => implementation.StartDate >= dataLinkServiceFrom) > 0);
                }
                else
                {
                    searchCriteriaBuilder.AddAnd(
                        p => p.DataLinks.Count(implementation => implementation.StartDate >= dataLinkServiceFrom && implementation.DataLink.Id == model.DataLinkId) > 0);
                }
            }
            if (model.DataLinkServiceTo != null)
            {
                var dataLinkServiceTo = new DateTime(model.DataLinkServiceTo.Value, 1, 1);

                //TODO Research need for this embedded IF.  Currently required as otherwise search returns platforms because other Data Links they implement
                if (model.DataLinkId == null)
                {
                    searchCriteriaBuilder.AddAnd(
                        p => p.DataLinks.Count(implementation => implementation.EndDate <= dataLinkServiceTo) > 0);
                }
                else
                {
                    searchCriteriaBuilder.AddAnd(
                        p => p.DataLinks.Count(implementation => implementation.EndDate <= dataLinkServiceTo && implementation.DataLink.Id == model.DataLinkId) > 0);
                }
            }
            if (model.SourceReleaseFrom != null)
            {
                searchCriteriaBuilder.AddAnd(p => p.SourceReleaseDate >= model.SourceReleaseFrom);
            }
            if (model.SourceReleaseTo != null)
            {
                searchCriteriaBuilder.AddAnd(p => p.SourceReleaseDate <= model.SourceReleaseTo);
            }
            if (model.DataLinkId != null)
            {
                searchCriteriaBuilder.AddAnd(p => p.DataLinks.Count(implementation => implementation.DataLink.Id == model.DataLinkId) > 0);
            }

            return searchCriteriaBuilder.ToSpecification();
        }

        /// <summary>
        /// Adds the data required for the select lists of the search bar to its view model
        /// </summary>
        /// <param name="searchModel">Model to populate</param>
        private void AddSelectListDataToSearchModel(SearchBarViewModel searchModel)
        {

            var nations = GetRepository<Nation>().Get();
            var selectListItems = new List<SelectListItem>();
            foreach (var nation in nations)
            {
                selectListItems.Add(new SelectListItem() { Text = nation.Name, Value = nation.Id.ToString() });
            }
            var selectListItem = new SelectListItem() { Value = "0", Text = "NATO" };
            selectListItems.Add(selectListItem);
            searchModel.Nations = new SelectList(selectListItems.OrderBy(n => n.Text), "Value", "Text");


            var datalinks = GetRepository<DataLink>().Get().OrderBy(dl => dl.Name);
            searchModel.DataLinks = new SelectList(datalinks, "Id", "Name");
        }

        private Platform ConvertToDomainModel(PlatformDetailsViewModel model)
        {

            var role = GetRepository<PlatformRole>().Get(model.RoleID);
            var documentOwner = GetRepository<DocumentOwner>().Get(model.NationID);
            var service = GetRepository<Service>().Get(model.ServiceID);
            var domainModel = default(Platform);
            if (model.ID == 0)
            {
                domainModel = new Platform(model.Name, documentOwner, service, model.ID);
            }
            else
            {
                domainModel = GetRepository<Platform>().Get(model.ID);
            }

            domainModel.Comment = model.Comment;
            domainModel.Name = model.Name;
            domainModel.Role = role;
            domainModel.Service = service;

            domainModel.Owner = documentOwner;
            domainModel.Version = model.Version;
            domainModel.RetirementDate = new DateTime(model.RetirementYear, 1, 1);
            domainModel.SourceReleaseDate = new DateTime(model.SourceReleaseDate, 1, 1);

            return domainModel;


        }

        private DataLinkViewModel ConvertDataLinkToViewModel(DataLink dataLink, int platformID)
        {
            var dataImplementationRepo = GetRepository<DataLinkImplementationDetail>();
            var implementationDetail = dataImplementationRepo.Get(m => m.DataLinkId == dataLink.Id && m.PlatformId == platformID).First();

            var priorityRepo = GetRepository<DataLinkImplementationPriority>();
            var priorityName = priorityRepo.Get(implementationDetail.PriorityId).Name;
            var priorities = priorityRepo.Get();
            var viewModel = new DataLinkViewModel()
            {
                DataLinkID = dataLink.Id,
                DataLinkName = dataLink.Name,
                ImplementationDetail = new DataLinkImplementationViewModel()
                {
                    EndDate = implementationDetail.EndDate.Year,
                    StartDate = implementationDetail.StartDate.Year,
                    DataLinkID = dataLink.Id,
                    PlatformID = implementationDetail.PlatformId,
                    PriorityID = implementationDetail.PriorityId,
                    Priorities = new SelectList(priorities, "Id", "Name"),
                    Priority = priorityName
                }
            };
            return viewModel;
        }

        private DataLinkImplementationViewModel NewDataLinkImplementationViewModel(int platformId, IEnumerable<DataLinkImplementationPriority> priorities)
        {
            var model = new DataLinkImplementationViewModel()
                {
                    PlatformID = platformId,
                    StartDate = DateTime.Today.Year,
                    EndDate = DateTime.Today.Year + 10,
                    Id = 0,
                    Priorities = new SelectList(priorities, "Id", "Name"),
                    PriorityID = priorities.First().Id,

                };

            return model;
        }


        /// <summary>
        /// Converts the data link implementation to a domain model.
        /// </summary>
        /// <param name="model">Data Link Implementation View Model to convert to a Domain model</param>
        /// <returns>Domain model of the Data Link Implementation</returns>
        private DataLinkImplementationDetail ConvertDataLinkImplementationToDomain(DataLinkImplementationViewModel model)
        {
            var platform = GetRepository<Platform>().Get(model.PlatformID);
            var dataLink = GetRepository<DataLink>().Get(model.DataLinkID);
            var priority = GetRepository<DataLinkImplementationPriority>().Get(model.PriorityID);
            var domainModel = new DataLinkImplementationDetail(platform, dataLink, priority, model.Id)
            {
                EndDate = new DateTime(model.EndDate, 1, 1),
                StartDate = new DateTime(model.StartDate, 1, 1)
            };

            return domainModel;
        }

        /// <summary>
        /// Create a new platform details view model
        /// </summary>
        /// <returns>A new platform details view model, with corresponding select lists</returns>
        private PlatformDetailsViewModel NewPlatformDetailsViewModel()
        {
            var platformViewModel = new PlatformDetailsViewModel();
            platformViewModel = AppendModelLists(platformViewModel);
            return platformViewModel;
        }

        /// <summary>
        /// Return a boolean value as to whether a Document owner is NATO
        /// </summary>
        /// <param name="platform">Document Owner to determine whether is NATO</param>
        /// <returns>boolean value as to whether a Document Owner is NATO</returns>
        public bool DocumentOwnerIsNtdlipNATO(DocumentOwner documentOwner)
        {
            var user = GetCurrentUser().CmsUser;
            var natoDocumentOwners = GetRepository<DocumentOwner>().GetNTDLIPNatoDocumentOwners();
            return natoDocumentOwners.Any(m => m.Id == documentOwner.Id);
        }
    }
}