using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders;
using Nato.Cms.App.Web.Models.Users.DeleteUserChecks.Builders.Interfaces;
using Nato.Cms.App.Web.Services;
using Nato.Cms.App.Web.Services.ListBuilderService;
using Nato.Cms.App.Web.Services.ListBuilderService.Implementations;
using Nato.Cms.App.Web.Services.UserServices;
using Nato.Cms.App.Web.Services.UserServices.Implementations;
using Nato.Cms.Domain.Models.DeleteUser;
using Nato.Cms.Domain.Services;
using Nato.Cms.Domain.Services.BackgroundTasks;
using Nato.Cms.Domain.Services.DGWM;
using Nato.Cms.Domain.Services.DGWM.Interfaces;
using Nato.Cms.Domain.Services.DocumentService;
using Nato.Cms.Domain.Services.DocumentService.FileStates;
using Nato.Cms.Domain.Services.DocumentService.Interfaces;
using Nato.Cms.Domain.Services.EntityServices;
using Nato.Cms.Domain.Services.EntityServices.Interfaces;
using Nato.Cms.Domain.Services.EntityServices.NatoWorkingStructures;
using Nato.Cms.Domain.Services.EntityServices.NTDLIP;
using Nato.Cms.Domain.Services.GroupServices.AdditionalRolesService;
using Nato.Cms.Domain.Services.MeetingServices;
using Nato.Cms.Domain.Services.MeetingServices.Interface;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance;
using Nato.Cms.Domain.Services.MeetingServices.MeetingAttendance.Interfaces;
using Nato.Cms.Domain.Services.PermissionService;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices;
using Nato.Cms.Domain.Services.SharePointServices.CalendarServices.Handlers;
using Nato.Cms.Domain.Services.UserService.AspNet.MembershipService;
using Nato.Cms.Domain.Services.UserService.DeleteUser;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Builders.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Interfaces;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators;
using Nato.Cms.Domain.Services.UserService.DeleteUser.Validators.Interfaces;
using Nato.Cms.Domain.Services.UserSessionService;
using Nato.Cms.Domain.Services.UserSessionService.Interfaces;
using Ninject.Modules;

namespace Nato.Cms.App.Web.Ninject
{
    /// <summary>
    /// Resolves simple dependencies between interfaces and concrete implementations.
    /// </summary>
    public class SimpleDependencyResolvers : NinjectModule
    {
        /// <summary>
        /// Sets up the binding between the interfaces and the concrete implementations.
        /// </summary>
        public override void Load()
        {
            // Misc bindings.
            Bind<ICalendarHandler>().To<SharePointCalendarHandler>();
            Bind<ICollaborationMailSender>().To<CollaborationMailSender>();
            Bind<IPermissionChecker>().To<PermissionChecker>();

            // Loads all the bindings for services.
            LoadServiceBindings();

            // Loads all the bindings for Delete User classes and interfaces.
            LoadDeleteUserBindings();
        }

        /// <summary>
        /// Loads all the bindings for services.
        /// </summary>
        private void LoadServiceBindings()
        {
            Bind<IImsDocumentViewConfigurationService>().To<ImsDocumentViewConfigurationService>();
            Bind<IDgwmWorkflowService>().To<DgwmWorkflowService>();
            Bind(typeof(IDocumentOwnerService<>)).To(typeof(DocumentOwnerService<>));
            Bind<IDocumentCollaborationService>().To<DocumentCollaborationService>();
            Bind<IImsDocumentService>().To<ImsDocumentService>();
            Bind<IDocumentActionCommentService>().To<DocumentActionCommentService>();
            Bind<IPlatformService>().To<PlatformService>();
            Bind<IPlatformRoleService>().To<PlatformRoleService>();
            Bind<IDataLinkService>().To<DataLinkService>();
            Bind<IServiceService>().To<ServiceService>();
            Bind<IPriorityService>().To<PriorityService>();
            Bind<ICalendarService>().To<CalendarService>();
            Bind<IBranchService>().To<BranchService>();
            Bind<INatoRankTitleService>().To<NatoRankTitleService>();
            Bind<INatoAgencyService>().To<NatoAgencyService>();
            Bind<ISupportStaffService>().To<SupportStaffService>();
            Bind<IMultinationalOrganisationService>().To<MultinationalOrganisationService>();
            Bind<INatoBodyService>().To<NatoBodyService>();
            Bind<INhqc3sGlobalRoleService>().To<Nhqc3sGlobalRoleService>();
            Bind<IFormsAuthenticationService>().To<FormsAuthenticationService>();
            Bind<IMembershipService>().To<AspMembershipService>();
            Bind<IMissingFileService>().To<MissingFileService>();
            Bind<INotificationService>().To<NotificationService>();
            Bind<ICommunityService>().To<CommunityService>();
            Bind<INationService>().To<NationService>();
            Bind<IReleasabilityService>().To<ReleasabilityService>();
            Bind<IUserService>().To<UserService>();
            Bind<IAdditionalAccountRoleService>().To<AdditionalAccountRoleService>();
            Bind<IAccountService>().To<AccountService>();
            Bind<IMeetingAttendeeService>().To<MeetingAttendeeService>();
            Bind<IDataLinkImplementationService>().To<DataLinkImplementationService>();
            Bind<IMeetingService>().To<MeetingService>();
            Bind<IGroupService>().To<GroupService>();
            Bind<IClassificationService>().To<ClassificationService>();
            Bind<IDeleteUserService>().To<DeleteUserService>();
            Bind<IArchivedUserDetailsService>().To<ArchivedUserDetailsService>();
            Bind<IDocumentService>().To<DocumentService>();
            Bind<IUserSessionService>().To<UserSessionService>();
            Bind<IDeleteUserBackgroundTaskService>().To<DeleteUserBackgroundTaskService>();
            Bind<IDeleteUserDocumentCheckedOutRecordService>().To<DeleteUserDocumentCheckedOutRecordService>();
            Bind<IBackgroundTasksManager>().To<BackgroundTasksManager>();
            Bind<IConfigurationItemEditionService>().To<ConfigurationItemEditionService>();
            Bind<IChangeProposalService>().To<ChangeProposalService>();
            Bind<IUpdateUserService>().To<UpdateUserService>();
            Bind<IListBuilderService>().To<ListBuilderService>();
        }

        /// <summary>
        /// Loads all the bindings for Delete User classes and interfaces.
        /// </summary>
        private void LoadDeleteUserBindings()
        {
            // Delete user validators.
            Bind<IDeleteUserRequestValidator>().To<DeleteUserValidator>();
            Bind<IDeleteUserValidator>().To<DeleteUserGlobalRoleValidator>();
            Bind<IDeleteUserValidator>().To<DeleteUserDocumentOriginatorValidator>();
            Bind<IDeleteUserValidator>().To<DeleteUserHeadOfBranchValidator>();
            Bind<IDeleteUserValidator>().To<DeleteUserLastGroupManagerValidator>();
            Bind<IDeleteUserValidator>().To<DeleteUserLastHeadOfDelegationValidator>();
            Bind<IDeleteUserValidator>().To<DeleteUserDocumentCheckedOutValidator>();
            Bind<IDeleteUserGlobalRoleValidator>().To<DeleteUserGlobalRoleValidator>();
            Bind<IDeleteUserDocumentOriginatorValidator>().To<DeleteUserDocumentOriginatorValidator>();
            Bind<IDeleteUserHeadOfBranchValidator>().To<DeleteUserHeadOfBranchValidator>();
            Bind<IDeleteUserLastGroupManagerValidator>().To<DeleteUserLastGroupManagerValidator>();
            Bind<IDeleteUserLastHeadOfDelegationValidator>().To<DeleteUserLastHeadOfDelegationValidator>();
            Bind<IDeleteUserDocumentCheckedOutValidator>().To<DeleteUserDocumentCheckedOutValidator>();
            Bind<IDeleteUserCollaborationOriginatorValidator>().To<DeleteUserCollaborationOriginatorValidator>();

            // Delete user domain model builders.
            Bind<IDeleteUserBuilder>().To<DeleteUserCalendarEventsRequestBuilder>();
            Bind<IDeleteUserBuilder>().To<DeleteUserGlobalRoleRequestBuilder>();
            Bind<IDeleteUserBuilder>().To<DeleteUserDocumentOriginatorRequestBuilder>();
            Bind<IDeleteUserBuilder>().To<DeleteUserDocumentReviewerRequestBuilder>();
            Bind<IDeleteUserBuilder>().To<DeleteUserHeadOfBranchRequestBuilder>();
            Bind<IDeleteUserBuilder>().To<DeleteUserLastGroupManagerRequestBuilder>();
            Bind<IDeleteUserBuilder>().To<DeleteUserLastHeadOfDelegationRequestBuilder>();
            Bind<IDeleteUserBuilder>().To<DeleteUserDocumentCheckedOutRequestBuilder>();
            Bind<IDeleteUserBuilder>().To<DeleteUserMeetingAttendeeRequestBuilder>();
            Bind<IDeleteUserBuilder>().To<DeleteUserCollaborationOriginatorRequestBuilder>();

            // Delete user builder factories.
            Bind<IDeleteUserBuilderFactory>().To<DeleteUserBuilderFactory>();
            Bind<IDeleteUserViewModelBuilderFactory>().To<DeleteUserViewModelBuilderFactory>();

            // Delete user view model builders.
            Bind<IDeleteUserViewModelBuilder>().To<DeleteUserGlobalRoleHolderViewModelBuilder>();
            Bind<IDeleteUserViewModelBuilder>().To<DeleteUserDocumentOriginatorViewModelBuilder>();
            Bind<IDeleteUserViewModelBuilder>().To<DeleteUserHeadOfBranchViewModelBuilder>();
            Bind<IDeleteUserViewModelBuilder>().To<DeleteUserLastGroupManagerViewModelBuilder>();
            Bind<IDeleteUserViewModelBuilder>().To<DeleteUserLastHeadOfDelegationViewModelBuilder>();
            Bind<IDeleteUserViewModelBuilder>().To<DeleteUserDocumentCheckedOutViewModelBuilder>();
            Bind<IDeleteUserViewModelBuilder>().To<DeleteUserCalendarEventsViewModelBuilder>();
            Bind<IDeleteUserViewModelBuilder>().To<DeleteUserMeetingAttendeeViewModelBuilder>();
            Bind<IDeleteUserViewModelBuilder>().To<DeleteUserDocumentReviewerViewModelBuilder>();
            Bind<IDeleteUserViewModelBuilder>().To<DeleteUserCollaborationOriginatorViewModelBuilder>();

            // New user assigned view model builders.
            Bind<IAssignNewDocumentOriginatorViewModelBuilder>().To<AssignNewDocumentOriginatorViewModelBuilder>();
            Bind<IAssignNewGlobalRoleHolderViewModelBuilder>().To<AssignNewGlobalRoleHolderViewModelBuilder>();
            Bind<IAssignNewHeadOfBranchViewModelBuilder>().To<AssignNewHeadOfBranchViewModelBuilder>();
            Bind<IAssignNewGroupManagerViewModelBuilder>().To<AssignNewGroupManagerViewModelBuilder>();
            Bind<IAssignNewHeadOfDelegationViewModelBuilder>().To<AssignNewHeadOfDelegationViewModelBuilder>();
            Bind<IAssignNewCollaborationOriginatorViewModelBuilder>().To<AssignNewCollaborationOriginatorViewModelBuilder>();
        }
    }
}
