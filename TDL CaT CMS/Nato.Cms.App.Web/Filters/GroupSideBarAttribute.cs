using System;
using System.Web.Mvc;
using Nato.Cms.App.Web.Helpers;
using Nato.Cms.Domain.Models;
using Nato.Cms.Domain.Repositories;
using Ninject;

namespace Nato.Cms.App.Web.Filters
{
    /// <summary>
    /// Attribute for passing the group property to the SideBar.
    /// </summary>
    public class GroupSideBarAttribute : ActionFilterAttribute
    {
        private int m_Id;

        private IKernel m_kernel;

        public GroupSideBarAttribute(int id, ResolverIdSource sourceType = ResolverIdSource.GroupId)
        {
            m_Id = id;
            SourceType = sourceType;
            m_kernel = NinjectHelper.GetDbResolverWithTransientScope();
        }

        /// <summary>
        /// Constructor which prepares the attribute.
        /// </summary>
        /// <param name="idProperty">The name of the property containing the ID of the group the sidebar is for.</param>
        public GroupSideBarAttribute(string idProperty, ResolverIdSource sourceType = ResolverIdSource.GroupId)
        {
            IdProperty = idProperty;
            SourceType = sourceType;
            m_kernel = NinjectHelper.GetDbResolverWithTransientScope();
        }

        /// <summary>
        /// The name of the property containing the database ID of the group the sidebar is for.
        /// </summary>
        public string IdProperty { get; set; }

        public ResolverIdSource SourceType { get; set; }

        /// <summary>
        /// Gets the ID from the group property and stores it in TempData so navigation controller can use it later.
        /// </summary>
        /// <param name="filterContext">The context the request is executing in.</param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var groupIdProperty = filterContext.Controller.ValueProvider.GetValue(IdProperty);

            if (groupIdProperty != null)
            {
                if (!string.IsNullOrEmpty(IdProperty))
                {
                    m_Id = Convert.ToInt32(groupIdProperty.AttemptedValue);
                }

                var groupId = default(int);

                switch (SourceType)
                {
                    case ResolverIdSource.GroupId:
                        groupId = m_Id;
                        break;
                    case ResolverIdSource.MeetingId:
                        groupId = GetGroupId_ViaMeeting(m_Id);
                        break;
                    case ResolverIdSource.ConfigurationItemId:
                        groupId = GetGroupId_ViaConfigurationItemId(m_Id);
                        break;
                    case ResolverIdSource.ConfigurationItemEditionId:
                        groupId = GetGroupId_ViaConfigurationItemEditionId(m_Id);
                        break;
                    case ResolverIdSource.DocumentId:
                        groupId = GetGroupId_ViaDocumentFileId(m_Id);
                        break;
                    case ResolverIdSource.ReportId:
                        groupId = GetGroupId_ViaReportId(m_Id);
                        break;
                    case ResolverIdSource.MovementId:
                        groupId = GetGroupId_ViaMovementId(m_Id);
                        break;
                    case ResolverIdSource.ActionItemId:
                        groupId = GetGroupId_ViaActionItemId(m_Id);
                        break;
                    case ResolverIdSource.VotingPeriodId:
                        groupId = GetGroupId_ViaVotingPeriodId(m_Id);
                        break;
                    case ResolverIdSource.AccountId:
                        groupId = GetGroupId_ViaAccountId(m_Id);
                        break;
                    case ResolverIdSource.MeetingActionItemId:
                        groupId = GetGroupId_ViaMeetingActionItemId(m_Id);
                        break;
                    default:
                        throw new NotImplementedException("The passed group source type has not been implemented.");
                }

                filterContext.Controller.TempData["SideBar_GroupId"] = groupId;
            }
            else
            {
                filterContext.Controller.TempData["SideBar_GroupId"] = null;
            }
        }

        /// <summary>
        /// Retrieve a Group ID via a MeetingActionItemId
        /// </summary>
        /// <param name="meetingActionItemID">Meeting Action Item ID to retrieve a group for</param>
        /// <returns>Id of the group related to the meeting action item</returns>
        private int GetGroupId_ViaMeetingActionItemId(int meetingActionItemID)
        {
            var meetingActionItemRepo = m_kernel.Get<GenericRepository<MeetingActionItem>>();
            return meetingActionItemRepo.Get(meetingActionItemID).Meeting.GroupId;
        }

        private int GetGroupId_ViaVotingPeriodId(int votingPeriodId)
        {
            var votingPeriodRepo = m_kernel.Get<GenericRepository<VotingPeriod>>();
            return votingPeriodRepo.Get(votingPeriodId).Meeting.Group.Id;
        }

        private int GetGroupId_ViaActionItemId(int meetingActionItemId)
        {
            var meetingRepo = m_kernel.Get<GenericRepository<MeetingActionItem>>();
            return meetingRepo.Get(meetingActionItemId).Meeting.GroupId;
        }

        private int GetGroupId_ViaMovementId(int movementId)
        {
            var movementRepo = m_kernel.Get<GenericRepository<Movement>>();
            return movementRepo.Get(movementId).Meeting.Group.Id;
        }

        private int GetGroupId_ViaMeeting(int meetingId)
        {
            var meetingRepo = m_kernel.Get<GenericRepository<Meeting>>();
            return meetingRepo.Get(meetingId).GroupId;
        }

        private int GetGroupId_ViaConfigurationItemId(int configurationItemId)
        {
            var configurationItemRepo = m_kernel.Get<GenericRepository<ConfigurationItem>>();
            return configurationItemRepo.Get(configurationItemId).GroupId;
        }

        private int GetGroupId_ViaConfigurationItemEditionId(int configurationItemEditionId)
        {
            var configurationItemEditionRepo = m_kernel.Get<GenericRepository<ConfigurationItemEdition>>();
            return configurationItemEditionRepo.Get(configurationItemEditionId).ConfigurationItem.GroupId;
        }

        private int GetGroupId_ViaDocumentFileId(int documentId)
        {
            var documentRepo = m_kernel.Get<GenericRepository<Document>>();
            return documentRepo.Get(documentId).SubmittedTo().Id;
        }

        private int GetGroupId_ViaReportId(int reportId)
        {
            var reportRepo = m_kernel.Get<GenericRepository<Report>>();
            return reportRepo.Get(reportId).Meeting.GroupId;
        }

        private int GetGroupId_ViaAccountId(int accountId)
        {
            var accountRepo = m_kernel.Get<GenericRepository<Account>>();
            return accountRepo.Get(accountId).Group.Id;
        }
    }
}
