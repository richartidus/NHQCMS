using Nato.Cms.App.Web.Services;
using Nato.Cms.Domain.Services;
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
            Bind<ICalendarHandler>().To<SharePointCalendarHandler>();
            Bind<ICalendarService>().To<CalendarService>();
            Bind<ICollaborationMailSender>().To<CollaborationMailSender>();
            Bind<IFormsAuthenticationService>().To<FormsAuthenticationService>();
            Bind<IMembershipService>().To<AspMembershipService>();
            Bind<IMissingFileService>().To<MissingFileService>();
            Bind<INotificationService>().To<NotificationService>();
            Bind<ICommunityService>().To<CommunityService>();
            Bind<INationService>().To<NationService>();
            Bind<IReleasabilityService>().To<ReleasabilityService>();
            Bind<IUserService>().To<UserService>();
            Bind<IDocumentCollaborationService>().To<DocumentCollaborationService>();
            Bind<IAdditionalAccountRoleService>().To<AdditionalAccountRoleService>();
            Bind<IAccountService>().To<AccountService>();
            Bind<IMeetingAttendeeService>().To<MeetingAttendeeService>();
            Bind<IPlatformService>().To<PlatformService>();
            Bind<IPlatformRoleService>().To<PlatformRoleService>();
            Bind<IServiceService>().To<ServiceService>();
            Bind<IDataLinkService>().To<DataLinkService>();
            Bind<IPriorityService>().To<PriorityService>();
            Bind<IDataLinkImplementationService>().To<DataLinkImplementationService>();
            Bind<IMeetingService>().To<MeetingService>();
            Bind<IGroupService>().To<GroupService>();
            Bind<IClassificationService>().To<ClassificationService>();
            Bind<IImsDocumentService>().To<ImsDocumentService>();
            Bind<IDocumentActionCommentService>().To<DocumentActionCommentService>();
            Bind<IPermissionChecker>().To<PermissionChecker>();
            Bind<IBranchService>().To<BranchService>();
            Bind<IDgwmWorkflowService>().To<DgwmWorkflowService>();
            Bind(typeof(IDocumentOwnerService<>)).To(typeof(DocumentOwnerService<>));
            Bind<INatoRankTitleService>().To<NatoRankTitleService>();
            Bind<INatoAgencyService>().To<NatoAgencyService>();
            Bind<ISupportStaffService>().To<SupportStaffService>();
            Bind<IMultinationalOrganisationService>().To<MultinationalOrganisationService>();
            Bind<INatoBodyService>().To<NatoBodyService>();
            Bind<IImsDocumentViewConfigurationService>().To<ImsDocumentViewConfigurationService>();
            Bind<IUserSessionService>().To<UserSessionService>();
        }
    }
}
